# L-Shaped Block Volume Calculator

A small ASP.NET Core (.NET 10) web application that calculates the **volume,
footprint area and surface area** of an *Orthogonal L-Shaped Prismatic Block*
&mdash; a prism whose cross-section is an L-shape (an outer rectangle with a
smaller rectangular notch removed from one corner).

The frontend is a single self-contained `index.html` file (HTML + CSS + vanilla
JS, navy-blue modern theme) served from `wwwroot/`. The backend exposes a JSON
endpoint at `POST /api/volume`.

## Project structure

```
LShapedBlockVolume/
├── Program.cs                  # Web host + API endpoints
├── VolumeCalculator.cs         # Core geometry (pure C#, easy to unit-test)
├── LShapedBlockVolume.csproj   # .NET 10 web SDK project
├── Dockerfile                  # For Render / any container host
├── README.md
└── wwwroot/
    └── index.html              # Modern navy-blue UI
```

## Running locally

Requires the **.NET 10 SDK**.

```bash
dotnet run
```

Then open <http://localhost:5000> (or whatever port the console prints).

## Building a release

```bash
dotnet publish -c Release -o ./publish
```

## Deploying to Render

1. Push this folder to a GitHub repository.
2. On <https://render.com> create a **New +  Web Service**.
3. Choose your repo and set the runtime to **Docker** (Render will detect the
   `Dockerfile` automatically).
4. Render injects a `PORT` environment variable; `Program.cs` already binds
   to it, so no extra configuration is needed.
5. Click **Create Web Service** &mdash; that&rsquo;s it.

## API

`POST /api/volume`

Request body (JSON):

```json
{
  "outerWidth":  4.0,
  "outerDepth":  3.0,
  "notchWidth":  1.5,
  "notchDepth":  1.0,
  "height":      2.5
}
```

Response body:

```json
{
  "isValid": true,
  "message": "Calculation successful.",
  "outerArea": 12,
  "notchArea": 1.5,
  "footprintArea": 10.5,
  "volume": 26.25,
  "surfaceArea": 56,
  "perimeter": 14
}
```

## The geometry

The L-shaped cross-section is the outer rectangle minus a corner notch:

```
footprint = (OuterWidth * OuterDepth) - (NotchWidth * NotchDepth)
volume    = footprint * Height
```

Because the notch is cut from a corner, the outer perimeter is preserved
(the inward step adds the exact length it removes), so:

```
perimeter    = 2 * (OuterWidth + OuterDepth)
surfaceArea  = 2 * footprint + perimeter * Height
```

## License

MIT &mdash; do whatever you like.
