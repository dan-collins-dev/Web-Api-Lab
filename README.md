# Web API Lab

## Overview

This is a lab lesson for [Code:You](https://code-you.org/)'s Software Development with C# pathway. This lab demonstrates how to build two projects within a project: 

- a rough API in .NET
- a console app to make requests to the API

There was an optional lesson on building a React front-end to make requests. I also chose to build the equivalent Svelte app. 

## To Run Locally

### Required Tools to Run

| Tools                                                  |
| ------------------------------------------------------ |
| .NET 10 SDK                                            |
| VS Code                                                |
| C# Dev Kit VSCode Extension                            |
| NodeJS (if you decide to run the Svelte or React apps) |

### Verify that you have the tools needed

In GitBash, run the following commands to ensure that you have both the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download) and [NodeJS](https://nodejs.org/en/download). If these commands do not output a version number, please install the respective tool.

#### .NET 10 SDK

```bash
dotnet --version
```

#### NodeJS

```bash
node -v
npm -v
```


### Running the Project

Once you have verified that the .NET SDK is installed as well as NodeJS, open GitBash and `cd` into the directory of your choice to clone the project.

```bash
git clone https://github.com/dan-collins-dev/Web-Api-Lab.git
```

`cd` into the `Web-Api-Lab` directory and run the following:

```bash
dotnet clean
dotnet build
```

In your current terminal, run the following to start the Web API:

```bash
dotnet run --project WebApiLab.API/WebApiLab.API.csproj
```

To run the console application that makes a request to the API, open a new terminal, cd into the root directory of the project and run:

```bash
dotnet run --project WebApiLab.Console/WebApiLab.Console.csproj
```


### Running the React App

To run the React app, first switch to the `react-frontend` branch by running the following command in the root of the project directory:

```bash
git checkout react-frontend
```

Follow the same steps to run the Web API. After starting the server, open a new terminal in the root directory of the project and run the following commands to start the React app.

```bash
cd WebApiLab.Web/
npm install
npm run dev
```


### Running the Svelte App

To run the Svelte app, first switch to the `svelte-frontend` branch by running the following command in the root of the project directory:

```bash
git checkout svelte-frontend
```

Follow the same steps to run the Web API. After starting the server, open a new terminal in the root directory of the project and run the following commands to start the Svelte app.

```bash
cd WebApiLab.Web/
npm install
npm run dev
```

