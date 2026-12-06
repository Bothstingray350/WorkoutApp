

## Installation

To run the application on your device:

1. Open the project folder in VS Code

2. Run the following in the terminal:
```bash
dotnet restore

dotnet dev-certs https --trust 

dotnet ef database update
```
If that doesn't work:
```bash
dotnet tool install --global dotnet-ef
```
Then:
```bash
dotnet ef database update
```

Then run:
```bash
dotnet run
```

Ctrl + click the line in the terminal that says something like: 

Now listening on: http://localhost:5256 (Port may be different)