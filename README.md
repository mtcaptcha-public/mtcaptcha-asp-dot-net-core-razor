# MTCaptcha ASP.NET Core Razor Demo

This is a demo application showcasing how to integrate and use the [MTCaptcha.NetCore](https://www.nuget.org/packages/MTCaptcha.NetCore) NuGet package in an ASP.NET Core application.

## Prerequisites

- .NET 9.0 SDK or later
- An MTCaptcha account with SiteKey and PrivateKey

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/mtcaptcha-public/mtcaptcha-asp-dot-net-core-razor.git
cd mtcaptcha-asp-dot-net-core-razor
```

### 2. Configure MTCaptcha

1. Create an `appsettings.Development.json` file (if it doesn't exist) or update the existing one
2. Add your MTCaptcha credentials:

```json
{
  "MTCaptcha": {
    "PrivateKey": "YOUR_PRIVATE_KEY_HERE",
    "SiteKey": "YOUR_SITE_KEY_HERE"
  }
}
```

**Important:** 
- Never commit your actual PrivateKey or SiteKey to version control
- The `appsettings.Development.json` file is committed as a template with placeholders - update it with your actual keys locally
- For production, use environment variables or Azure Key Vault
- The `appsettings.Production.json` file is excluded via `.gitignore` for production secrets

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Run the Application

```bash
dotnet run
```

The application will start on `http://localhost:5211` (or `https://localhost:7061` for HTTPS).

### 5. Test the Demo

1. Open your browser and navigate to `http://localhost:5211`
2. **Customize the captcha** (optional):
   - Choose between Normal or Mini captcha size
   - Select a style/theme (Default, Dark, Light, Blue, Green)
   - Choose custom text or enter your own message
   - Click "Apply Customization" to see the changes
3. Complete the MTCaptcha challenge
4. Click "Verify Token" to test server-side verification
5. You should see a success message if the verification is successful

## Project Structure

```
├── Controllers/
│   ├── CaptchaController.cs    # Handles token verification
│   └── ConfigController.cs     # Provides configuration endpoint
├── wwwroot/
│   └── index.html              # Demo UI
├── Program.cs                  # Application startup and configuration
├── appsettings.json            # Base configuration (no secrets)
└── appsettings.Development.json # Development configuration (add your keys here)
```

## How It Works

### Frontend Integration

The demo uses the MTCaptcha JavaScript SDK to render the captcha widget. The widget is initialized with your SiteKey and provides a token upon successful completion.

### Customization Features

The demo includes a customization panel that allows you to:

1. **Captcha Size**:
   - **Normal**: Standard size captcha
   - **Mini**: Compact captcha suitable for mobile devices

2. **Style/Theme Options**:
   - **Default**: MTCaptcha default styling
   - **Dark Theme**: Dark color scheme
   - **Light Theme**: Light color scheme
   - **Blue Theme**: Blue accent colors
   - **Green Theme**: Green accent colors

3. **Custom Text Options**:
   - **Default Text**: MTCaptcha default message
   - **Friendly Message**: Casual, user-friendly text
   - **Professional Message**: Formal, security-focused text
   - **Simple Message**: Short and concise text
   - **Custom**: Enter your own custom verification message

These customization options help demonstrate the flexibility of the MTCaptcha widget and can be easily integrated into your own applications.

### Backend Verification

The `CaptchaController` exposes a `/api/captcha/verify` endpoint that:
1. Receives the token from the frontend
2. Uses the `IMTCaptchaService` to verify the token with MTCaptcha's servers
3. Returns the verification result

### Configuration

The MTCaptcha service is registered in `Program.cs` using:

```csharp
builder.Services.AddMTCaptcha(builder.Configuration.GetSection("MTCaptcha"));
```

This reads the configuration from `appsettings.json` or `appsettings.Development.json`.

## API Endpoints

- `GET /` - Redirects to the demo page
- `GET /index.html` - Demo page with MTCaptcha widget
- `GET /api/config` - Returns the SiteKey (for frontend initialization)
- `GET /mtcaptcha-config.js` - JavaScript configuration endpoint
- `POST /api/captcha/verify` - Verifies the MTCaptcha token

## NuGet Package

This demo uses the [MTCaptcha.NetCore](https://www.nuget.org/packages/MTCaptcha.NetCore) package (version 0.5.0).

To add it to your own project:

```bash
dotnet add package MTCaptcha.NetCore --version 0.5.0
```

Or via Package Manager Console:

```
Install-Package MTCaptcha.NetCore -Version 0.5.0
```

## Security Notes

- **Never commit secrets**: Always use `appsettings.Development.json` (which is gitignored) or environment variables for sensitive configuration
- **Production deployment**: Use secure configuration management (Azure Key Vault, AWS Secrets Manager, etc.) for production environments
- **Domain whitelisting**: Ensure your domain is whitelisted in the MTCaptcha dashboard

## Troubleshooting

### MTCaptcha widget doesn't load

1. Verify your SiteKey is correct
2. Check that your domain is whitelisted in the MTCaptcha dashboard
3. Check the browser console for JavaScript errors

### Token verification fails

1. Verify your PrivateKey is correct
2. Ensure the token hasn't expired (tokens are time-limited)
3. Check the server logs for detailed error messages

## License

This demo project is provided as-is for demonstration purposes.

## Support

For issues with the MTCaptcha.NetCore package, please visit:
- NuGet Package: https://www.nuget.org/packages/MTCaptcha.NetCore
- MTCaptcha Documentation: https://www.mtcaptcha.com/

