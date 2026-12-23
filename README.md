# C# workshops • Weeks 1–7

Extract the whole archive. Each week under [C#](C%23/) contains its original lecture notes, workshop instructions and a completed project. The starter snippets in the handouts are for comparison. Open the project folder to see the answers.

## Run the console workshops

Use the .NET 10 SDK. From this folder, run `dotnet build "C#/ConsoleApp1.sln"` to build the six console workshops and the original bank account demo. To run one project, choose its command below.

| Week | Command | What to try |
| --- | --- | --- |
| 1 | `dotnet run --project "C#/Week-1/PersonalDetails"` | Print the student details and the quote stored in a separate class. |
| 2 | `dotnet run --project "C#/Week 2/VariablesAndDatatypes"` | Check the circle calculations, type conversions, arrays, age and collections. |
| 3 | `dotnet run --project "C#/Week 3/OperatorsAndControlFlow"` | At the prompts, enter `20` and `4`. Try `0` for the second input to test the error handler. |
| 4 | `dotnet run --project "C#/Week 4/ClassObjectMethods"` | Enter `Friday`, `85` and `100`. Compare the two percentage calculations. |
| 5 | `dotnet run --project "C#/Week 5/OOPPrinciples"` | Compare deposit and withdrawal checks, overloaded methods and overridden methods. |
| 6 | `dotnet run --project "C#/Week 6/DelegatesAndLINQ"` | Follow the LINQ filters, tour report, discounts and delegate outputs. |

Week 4 deliberately prints both calculations. Dividing integers first gives `85 / 100 = 0`. Casting before division gives `0.85`, so multiplying by 100 gives 85%. To inspect the values in the debugger, set breakpoints on the two calculations and step through them.

The written answers are [Week 4 • Constructors](C%23/Week%204/Task7-Research.md) and [Week 5 • SOLID principles](C%23/Week%205/SOLID-Research.md). The extra [bank account demo](C%23/demo/) is independent of the Week 5 exercises.

## Run Week 7

The [MAUI Blazor Hybrid project](C%23/Week%207/MauiBlazorHybrid/) contains the three new pages in `Components/Pages`. Use the menu to open **Intro**, **Profile** and **Monkeys**. On the last page, choose **Clear list** to check the empty state, then **Restore list** to bring the cards back.

**Web preview** • From this folder, run `dotnet run --project "MyApp/MyApp.Web" --launch-profile http` and open [localhost on port 5105](http://localhost:5105). This uses the .NET 10 SDK and shares the Week 7 pages with the native app. Keep `MyApp` and `C#` together so the shared project references resolve.

**Native app** • Install the MAUI workload and the platform tools in the [Week 7 workshop](C%23/Week%207/Week%207%20Workshop%20-%20MAUI%20Blazor%20Hybrid.md). From `C#/Week 7/MauiBlazorHybrid`, use the command for your target.

| Target | Command |
| --- | --- |
| Windows | `dotnet run -f net10.0-windows10.0.19041.0` |
| Mac Catalyst | `dotnet run -f net10.0-maccatalyst` |
| Android device or emulator | `dotnet run -f net10.0-android` |

## Sample data and images

- Week 1 preserves the supplied student information, including a masked phone number and sample email. Week 2 uses the workshop example birthday and lucky number.
- Week 7 uses the specified sample name, course and batch with an illustrated avatar. Replace `wwwroot/images/student1.jpg` and edit the variables in `Profile.razor` to personalize it.
- The classroom photograph comes from [Informatics College Pokhara](https://icp.edu.np/images/homepage/image-right.webp). The [three monkey photos](https://github.com/jamesmontemagno/app-monkeys) are bundled so the cards work offline after installation.
