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
├── Program.cs
│
├── Pipeline/
│   └── Pipeline.cs
│
├── Validator/
│   └── Validator.cs
│
├── Calculator/
│   └── Calculator.cs
│
├── Interfaces/
│   └── Interfaces.cs
│
├── MetaObject/
│   └── MetaObject.cs
│
└── Exceptions/
    └── Exceptions.cs
```


## project clases and interface
class MetaObject \
class Validator \
class Exeptions \
class Calculator \
class Report \
class HandlingFile \
class Pipline \
interface Readbol \
interface Writebol

## detail structur classses and interface
### interface IReder
public String ReadData(string path)
### interface IWriter
public String WriteData(string path)

### class HndlineFile
inherits:\
interface Read\
interface Write\
\
methods:\
public String ReadData(string path)\
public String WriteData(string path)

### class MetaObject
constractor:\
List string DataList\
\
method:
public List dictonary DataObject

### Calculator
Method:\
public string exucute(List <string> allData) \
private List Dictionary Data() \
private string Result() \
private int CalculateResulte(string order, string answer)

