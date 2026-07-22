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


## Class and interface structur

### src/Cli
#### BatchMode
public bool CanHandle(string[] args)\
public void Run(string[] args)

--------------------------
#### BatchRunner
public void Run(NaiveBayesModel model, List<string> featureColumns, List<Dictionary<string, string>> inputRows, string outputPath)\

-------------------------------------
### src/Calculator
#### Devaind
public (List<Dictionary<string, string>> Rows, string[] Headers) excute()\
private List<Dictionary<string, string>> Data(string[] headers)\
private Dictionary<string, string> DictData(string[] headers, string lineData)

### src/data
#### CsvRowLoader
public static (List<Dictionary<string, string>> Rows, string[] Headers) Load(INreadable reader, string path)\

#### CsvWriter
public void WritePredictions(string path, List<string> featureColumns, List<Dictionary<string, string>> rows, List<string> predictions, string predictionColumnName)

-----------------------------------
### src/Validator
#### CsvValidator
public string[] CleanRows()

-----------------------------------------
### src/Models
#### ModelBuilder
public (NaiveBayesModel Model, List<string> FeatureColumns) Build(string trainPath)

#### NaiveBayesModel
(Data container without methods, contains properties: Labels, Priors, Conditional, Unseen)

-----------------------------------
### src/Traning
#### NaiveBayesTrainer
public NaiveBayesModel Train(string[] headers, List<Dictionary<string, string>> rows)\
private static Dictionary<string, double> CalculatePriors(List<Dictionary<string, string>> rows, string targetColumn, List<string> labels)\
private static Dictionary<(string, string, string), double> CalculateConditional(List<Dictionary<string, string>> rows, string targetColumn, List<string> featureColumns, List<string> labels)\
private static Dictionary<(string, string), double> CalculateUnseen(List<Dictionary<string, string>> rows, string targetColumn, List<string> featureColumns, List<string> labels)

----------------------------------------------
### src/Prediction
#### NaiveBayesPredictor
public string Predict(NaiveBayesModel model, Dictionary<string, string> sample)

-------------------------------------------
### src/Pipline
#### Pipline
public void excute()\
private string[] ReadFile(string filename)

-----------------------------------------
### src/Interfaces
#### IAppMode
bool CanHandle(string[] args);\
void Run(string[] args);

#### IBatchRunner
void Run(NaiveBayesModel model, List<string> featureColumns, List<Dictionary<string, string>> inputRows, string outputPath);

#### IInteractiveRunner
void Run(NaiveBayesModel model, List<string> featureColumns);

#### InteractiveMode
public bool CanHandle(string[] args)
public void Run(string[] args)

#### InteractiveRunner
public void Run(NaiveBayesModel model, List<string> featureColumns)
private static Dictionary<string, string>? ReadSampleFromUser(List<string> featureColumns)

#### ICsvWriter
void WritePredictions(string path, List<string> featureColumns, List<Dictionary<string, string>> rows, List<string> predictions, string predictionColumnName);

#### IModelBuilder
(NaiveBayesModel Model, List<string> FeatureColumns) Build(string trainPath);

#### INreadable
string[] LoadFile(string path);

#### IPredictor
string Predict(NaiveBayesModel model, Dictionary<string, string> sample);

#### ITrainer
public NaiveBayesModel Train(string[] headers, List<Dictionary<string, string>> rows);