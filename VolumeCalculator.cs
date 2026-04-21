namespace LShapedBlockVolume;

/// <summary>
/// Input dimensions for an Orthogonal L-Shaped Prismatic Block.
///
/// The L-shape sits in the X-Y plane and is extruded along the Z axis (Height).
/// It is built from an outer rectangle (OuterWidth x OuterDepth) with a smaller
/// rectangular notch (NotchWidth x NotchDepth) removed from one corner.
///
///     +-----------------------+      ^ Y (Depth)
///     |                       |      |
///     |        OUTER          |      |
///     |                       |      |
///     |           +-----------+      |
///     |           |  NOTCH    |      |
///     |           |  removed  |      |
///     +-----------+-----------+      +----> X (Width)
///
/// All dimensions are in the same linear unit (the UI uses metres).
/// Volume is therefore returned in cubic units of that same unit.
/// </summary>
public record LBlockInput(
    double OuterWidth,
    double OuterDepth,
    double NotchWidth,
    double NotchDepth,
    double Height);

public record LBlockResult(
    bool IsValid,
    string Message,
    double OuterArea,
    double NotchArea,
    double FootprintArea,
    double Volume,
    double SurfaceArea,
    double Perimeter);

public static class VolumeCalculator
{
    public static LBlockResult Compute(LBlockInput input)
    {
        // ---- Validation -------------------------------------------------
        if (input.OuterWidth <= 0 || input.OuterDepth <= 0 || input.Height <= 0)
        {
            return Invalid("Outer width, outer depth and height must all be greater than zero.");
        }

        if (input.NotchWidth < 0 || input.NotchDepth < 0)
        {
            return Invalid("Notch dimensions cannot be negative.");
        }

        if (input.NotchWidth >= input.OuterWidth)
        {
            return Invalid("The notch width must be smaller than the outer width.");
        }

        if (input.NotchDepth >= input.OuterDepth)
        {
            return Invalid("The notch depth must be smaller than the outer depth.");
        }

        // ---- Core calculation -------------------------------------------
        double outerArea = input.OuterWidth * input.OuterDepth;
        double notchArea = input.NotchWidth * input.NotchDepth;
        double footprint = outerArea - notchArea;     // L-shaped cross section
        double volume    = footprint * input.Height;  // prismatic extrusion

        // Perimeter of an L-shape with a corner notch removed equals the
        // perimeter of the outer rectangle (the notch contributes the same
        // total horizontal+vertical run, just rerouted inwards).
        double perimeter = 2 * (input.OuterWidth + input.OuterDepth);

        // Surface area = 2 * footprint (top + bottom) + perimeter * height (walls)
        double surfaceArea = (2 * footprint) + (perimeter * input.Height);

        return new LBlockResult(
            IsValid: true,
            Message: "Calculation successful.",
            OuterArea: Round(outerArea),
            NotchArea: Round(notchArea),
            FootprintArea: Round(footprint),
            Volume: Round(volume),
            SurfaceArea: Round(surfaceArea),
            Perimeter: Round(perimeter));
    }

    private static LBlockResult Invalid(string message) =>
        new(false, message, 0, 0, 0, 0, 0, 0);

    private static double Round(double value) => Math.Round(value, 4);
}
