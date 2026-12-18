## FlashaTraining-Month2-Task02
---
## Getting Started

First, clone the project to your computer:

```bash
git clone <your-github-repo-url>
```

*(Or in Visual Studio: select **Clone a repository**, paste the GitHub repository link, and click **Clone**.)*

---

## 1. `Flasha.MvcDemo` (ASP.NET Core MVC)

A basic Academy Courses website built using the **Model-View-Controller (MVC)** pattern. It uses a `Course` model, a `CoursesController` with an in-memory list of sample courses, and a Razor View to render an HTML table in the browser.

### How to Run in Visual Studio

1. Open the `Flasha.MvcDemo` folder.
2. Double-click the solution file (`Flasha.MvcDemo.slnx` or `.sln`) to open it in Visual Studio.
3. Click the green **Play / Run** button (`https` or `http`) in the top toolbar, or press **F5**.
4. Your default browser will open automatically.
5. Click **Courses** in the top navigation bar (or go to `/Courses`) to view the list of courses.

---

## 2. `Flasha.ApiDemo` (ASP.NET Core Web API)

A simple controller-based Web API for Academy Courses using `[ApiController]` and attribute routing. Instead of returning HTML pages, it returns structured **JSON** data and HTTP status codes.

### Available Endpoints

| Method | Route | Description | Status Code |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/courses` | Returns all courses as JSON | `200 OK` |
| `GET` | `/api/courses/{id}` | Returns one course by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/courses` | Adds a new course from a JSON body | `200 OK` (or `201 Created`) |

### How to Run in Visual Studio

1. Open the `Flasha.ApiDemo` folder.
2. Double-click the solution file (`Flasha.ApiDemo.slnx` or `.sln`) to open it in Visual Studio.
3. Click the green **Play / Run** button (`https` or `http`) in the top toolbar, or press **F5**.
4. Visual Studio will start the API and open a browser window (note the `localhost` URL and port number in the address bar, for example `https://localhost:7123`).
5. Keep Visual Studio running and open **Postman** to test the endpoints using that base URL.
---

## Prerequisites

* **Visual Studio 2022** (or newer) with the **ASP.NET and web development** workload installed
* [.NET SDK](https://dotnet.microsoft.com/download)
* [Postman](https://www.postman.com/downloads/) (for testing the Web API endpoints)
