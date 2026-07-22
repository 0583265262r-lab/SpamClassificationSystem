# SpamClassificationSystem
 
This program solves the problem of manually \
checking emails for spam, saving a lot of time.

To be successful, the program should analyze \
emails and send spam emails to spam.

It's a failure if the correct emails are sent to spam, \
even if the system is confident that this is how it should be and doesn't see the problem.

## project details and requirements
|**D**|**R**|**mix**|
|-|-|
|Obtaining data from a CSV file|Data retrieval|logical calculations|
|using a dictionary|groups of split files|file splitting logic|
||mail verification|

## Project Structure

```text
SpamClassificationSystem/
│
├── src/
│   ├── Cli/
│   │   ├── BatchMode.cs
│   │   ├── BatchRunner.cs
│   │   ├── IAppMode.cs
│   │   ├── IBatchRunner.cs
│   │   ├── InteractiveMode.cs
│   │   └── InteractiveRunner.cs
│   │
│   ├── data/
│   │   ├── CsvRowLoader.cs
│   │   ├── CsvWriter.cs
│   │   └── ReadFile.cs
│   │
│   ├── Interfaces/
│   │   ├── ICsvWriter.cs
│   │   ├── IModelBuilder.cs
│   │   ├── IPredictor.cs
│   │   └── IReadFile.cs
│   │
│   ├── Models/
│   │   ├── ModelBuilder.cs
│   │   └── NaiveBayesModel.cs
│   │
│   ├── Pipeline/
│   │   └── Pipline.cs
│   │
│   ├── Prediction/
│   │   └── NaiveBayesPredictor.cs
│   │
│   ├── SampleData/
│   │   ├── input.csv
│   │   └── train.csv
│   │
│   ├── Traning/
│   │   ├── ITrainer.cs
│   │   └── Train.cs
│   │
│   └── Validator/
│       └── validatir.cs
│
├── .gitignore
├── predictions.csv
├── Program.cs
└── README.md
```


## Class and Interface Structure

### src/Cli

#### BatchMode
Runs when two CLI arguments are passed to process CSV files in bulk.
Connects with `IAppMode` to fit into mode selection, and uses loaders, the model, and `CsvWriter` to handle full predictions for a file.
- public bool CanHandle(string[] args) — checks commands
- public void Run(string[] args) — runs the process

#### BatchRunner
Runs to process data rows one by one and get predictions.
Connects with `IPredictor` to calculate classes for each row and with `ICsvWriter` to save the final result to disk.
- public void Run(NaiveBayesModel model, List<string> featureColumns, List<Dictionary<string, string>> inputRows, string outputPath) — calculates results

#### IInteractiveRunner
Runs as a contract for the interactive user console interface.
Connects with `NaiveBayesModel` to pass the trained model into the interactive prompt process.
- void Run(NaiveBayesModel model, List<string> featureColumns); — starts the prompt

#### InteractiveMode
Runs when one CLI argument is passed to talk to the user in real time.
Connects with `IAppMode` for a unified startup structure and with `IInteractiveRunner` to hand over control to the console prompt.
- public bool CanHandle(string[] args) — checks commands
- public void Run(string[] args) — turns on interactive mode

----------------------------------------------
### src/Calculator

#### Devaind
Runs during raw text parsing to turn strings into dictionary lists.
Connects with `CsvRowLoader` to supply structured key-value data converted from raw text lines.
- public (List<Dictionary<string, string>> Rows, string[] Headers) excute() — gets data
- private List<Dictionary<string, string>> Data(string[] headers) — parses rows
- private Dictionary<string, string> DictData(string[] headers, string lineData) — maps words

---------------------------------------------------------------------
### src/data

#### CsvRowLoader
Runs whenever a CSV file needs to be read and checked from disk.
Connects with `INreadable` to read data, `CsvValidator` to clean up, and `Devaind` to format rows.
- public static (List<Dictionary<string, string>> Rows, string[] Headers) Load(INreadable reader, string path) — opens file

#### CsvWriter
Runs at the end of batch mode to save classification results.
Connects with `ICsvWriter` to follow the export contract and save finished predictions into a CSV file.
- public void WritePredictions(string path, List<string> featureColumns, List<Dictionary<string, string>> rows, List<string> predictions, string predictionColumnName) — saves results

--------------------------------------------------
### src/Validator

#### CsvValidator
Runs while loading files to check for bad or missing data.
Connects with `CsvRowLoader` to filter out corrupted or incomplete rows before parsing starts.
- public string[] CleanRows() — cleans data

-----------------------------------------------------
### src/Models

#### ModelBuilder
Runs before training to coordinate file reading and build the model.
Connects with `INreadable` for reading, `CsvRowLoader` for loading, `ITrainer` for training, and returns a `NaiveBayesModel`.
- public (NaiveBayesModel Model, List<string> FeatureColumns) Build(string trainPath) — creates model

#### NaiveBayesModel
Runs as a storage container to hold prior and conditional probabilities.
Connects with `ITrainer` (which fills it) and `IPredictor`/runners (which use its data to classify input).

----------------------------------------------------------
### src/Traning

#### NaiveBayesTrainer
Runs during training to calculate probabilities for the Naive Bayes algorithm.
Connects with `ITrainer` to follow the rule set and creates a `NaiveBayesModel` filled with calculated math values.
- public NaiveBayesModel Train(string[] headers, List<Dictionary<string, string>> rows) — trains model
- private static Dictionary<string, double> CalculatePriors(List<Dictionary<string, string>> rows, string targetColumn, List<string> labels) — calculates base odds
- private static Dictionary<(string, string, string), double> CalculateConditional(List<Dictionary<string, string>> rows, string targetColumn, List<string> featureColumns, List<string> labels) — calculates matches
- private static Dictionary<(string, string), double> CalculateUnseen(List<Dictionary<string, string>> rows, string targetColumn, List<string> featureColumns, List<string> labels) — handles new words

----------------------------------------------------------
### src/Prediction

#### NaiveBayesPredictor
Runs when new data arrives to guess the correct class (spam or not spam).
Connects with `IPredictor` to implement the interface and uses `NaiveBayesModel` to calculate chances.
- public string Predict(NaiveBayesModel model, Dictionary<string, string> sample) — returns answer

--------------------------------------------------------
### src/Pipline

#### Pipline
Runs as a main controller to automatically execute the whole workflow from reading to predicting.
Connects with `ModelBuilder` to set up the model and `NaiveBayesPredictor` to get prediction results.
- public void excute() — starts process
- private string[] ReadFile(string filename) — reads file

-------------------------------------------------------------------
### src/Interfaces

#### IAppMode
Runs as a contract to define and execute different program modes.
Connects with `BatchMode` and `InteractiveMode` classes that implement its behavior.
- bool CanHandle(string[] args); — checks commands
- void Run(string[] args); — starts mode

#### IBatchRunner
Runs as a contract for batch processing and saving predictions.
Connects with `BatchRunner` which implements the logic, and uses `NaiveBayesModel`.
- void Run(NaiveBayesModel model, List<string> featureColumns, List<Dictionary<string, string>> inputRows, string outputPath); — starts batch list

#### InteractiveRunner
Runs in interactive mode to read input from the console and print results.
Connects with `IInteractiveRunner` to follow the interface, `IPredictor` to evaluate input, and `NaiveBayesModel`.
- public void Run(NaiveBayesModel model, List<string> featureColumns) — asks questions
- private static Dictionary<string, string>? ReadSampleFromUser(List<string> featureColumns) — reads user input

#### ICsvWriter
Runs as a contract to save prediction results into an external CSV file.
Connects with `CsvWriter` which implements saving data to disk.
- void WritePredictions(string path, List<string> featureColumns, List<Dictionary<string, string>> rows, List<string> predictions, string predictionColumnName); — saves data

#### IModelBuilder
Runs as a contract to build and prepare a trained model from a training file.
Connects with `ModelBuilder` which handles building, and returns a `NaiveBayesModel`.
- (NaiveBayesModel Model, List<string> FeatureColumns) Build(string trainPath); — builds model

#### INreadable
Runs as a contract to abstractly read text files from disk.
Connects with `CsvRowLoader` and `ModelBuilder` to avoid hard dependency on the file system.
- string[] LoadFile(string path); — reads text

#### IPredictor
Runs as a contract to classify incoming data samples.
Connects with `NaiveBayesPredictor` which performs classification, and uses `NaiveBayesModel`.
- string Predict(NaiveBayesModel model, Dictionary<string, string> sample); — returns answer

#### ITrainer
Runs as a contract for training the model on prepared table data.
Connects with `NaiveBayesTrainer` which executes training, and works with `NaiveBayesModel`.
- public NaiveBayesModel Train(string[] headers, List<Dictionary<string, string>> rows); — trains model

---------------------------------------
## UML
```text
[Main / App Entry]
 │
 ├──► [BatchMode] (implements IAppMode)
 │     ├──► Devaind.excute()
 │     ├──► INreadable.LoadFile()
 │     ├──► ModelBuilder.Build() ──► CsvRowLoader.Load() ──► CsvValidator.CleanRows()
 │     │                         └──► NaiveBayesTrainer.Train() ──► creates NaiveBayesModel
 │     └──► BatchRunner.Run()
 │           ├──► NaiveBayesPredictor.Predict() (using NaiveBayesModel)
 │           └──► CsvWriter.WritePredictions()
 │
 ├──► [InteractiveMode] (implements IAppMode)
 │     ├──► ModelBuilder.Build() ──► (creates NaiveBayesModel)
 │     └──► InteractiveRunner.Run()
 │           └──► NaiveBayesPredictor.Predict() (using NaiveBayesModel)
 │
 └──► [Pipline]
       ├──► ModelBuilder.Build()
       └──► NaiveBayesPredictor.Predict()
   ```