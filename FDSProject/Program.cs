#include <iostream>
#include <vector>
#include <string>
#include <fstream>
#include <sstream>

using namespace std;

// ===== Base Class =====
class Transaction
{
    protected:
    double amount;
    string date, category, description;
    public:
    Transaction(double amt, string dt, string cat, string desc)
        : amount(amt), date(dt), category(cat), description(desc) { }
    virtual void display() const = 0;
    virtual double calculateAnnualTotal() const = 0;
    virtual ~Transaction() { }
};

// ===== Income Class =====
class Income : public Transaction {
protected:
    string incomeSource, frequency, paymentMethod;

public:
    Income(double amt, string dt, string cat, string desc,
           string src, string freq, string payMethod)
        : Transaction(amt, dt, cat, desc), incomeSource(src), frequency(freq), paymentMethod(payMethod) { }

void display() const override {
        cout << "[Income] " << amount << " from " << incomeSource << " on " << date << endl;
    }

    double calculateAnnualTotal() const override {
        if (frequency == "Monthly") return amount * 12;
if (frequency == "Weekly") return amount * 52;
return amount; // Yearly or default
    }
};

// ===== Expense Class =====
class Expense : public Transaction
{
protected:
    string expenseType, paidDate;
bool isEssential;

public:
    Expense(double amt, string dt, string cat, string desc,
            string type, string pDate, bool essential)
        : Transaction(amt, dt, cat, desc), expenseType(type), paidDate(pDate), isEssential(essential) { }

void display() const override {
        cout << "[Expense] " << amount << " on " << expenseType << " (" << (isEssential ? "Essential" : "Non-Essential") << ") on " << paidDate << endl;
    }

    double calculateAnnualTotal() const override {
        return amount; // Simple one-time expense
    }
};

// ===== Derived Classes =====

class SalaryIncome : public Income
{
private:
    double salaryAmount, bonus;

public:
    SalaryIncome(double amt, string dt, string cat, string desc,
                 string src, string freq, string payMethod,
                 double salary, double bon)
        : Income(amt, dt, cat, desc, src, freq, payMethod),
          salaryAmount(salary), bonus(bon) { }

void display() const override {
        cout << "[Salary] " << salaryAmount << " + Bonus: " << bonus << " from " << incomeSource << endl;
    }

    double calculateAnnualTotal() const override {
        if (frequency == "Monthly") return (salaryAmount + bonus) * 12;
if (frequency == "Weekly") return (salaryAmount + bonus) * 52;
return salaryAmount + bonus;
    }
};

class InvestmentIncome : public Income
{
private:
    string investmentType;
double returnsAmount;

public:
    InvestmentIncome(double amt, string dt, string cat, string desc,
                     string src, string freq, string payMethod,
                     string invType, double returns)
        : Income(amt, dt, cat, desc, src, freq, payMethod),
          investmentType(invType), returnsAmount(returns) { }

void display() const override {
        cout << "[Investment] " << investmentType << ": Return " << returnsAmount << endl;
    }

    double calculateAnnualTotal() const override {
        return returnsAmount;
    }
};

class GroceriesExpense : public Expense
{
private:
    double groceryAmount;
vector<string> itemsBought;
string storeName;

public:
    GroceriesExpense(double amt, string dt, string cat, string desc,
                     string type, string pDate, bool essential,
                     double gAmt, vector<string> items, string store)
        : Expense(amt, dt, cat, desc, type, pDate, essential),
          groceryAmount(gAmt), itemsBought(items), storeName(store) { }

void display() const override {
        cout << "[Groceries] " << groceryAmount << " at " << storeName << ", Items: ";
for (const auto&item : itemsBought)
            cout << item << " ";
cout << endl;
    }

    double calculateAnnualTotal() const override {
        return groceryAmount * 52; // assuming weekly grocery
    }
};

class TransportExpense : public Expense
{
private:
    double transportAmount, distanceTravelled;
string transportType;

public:
    TransportExpense(double amt, string dt, string cat, string desc,
                     string type, string pDate, bool essential,
                     double tAmt, string tType, double distance)
        : Expense(amt, dt, cat, desc, type, pDate, essential),
          transportAmount(tAmt), transportType(tType), distanceTravelled(distance) { }

void display() const override {
        cout << "[Transport] " << transportAmount << " by " << transportType << " over " << distanceTravelled << " km" << endl;
    }

    double calculateAnnualTotal() const override {
        return transportAmount * 52; // assuming weekly commute
    }
};

// ===== File Reader Function =====
void loadTransactions(const string& filename, vector<Transaction*>& transactions)
{
    ifstream file(filename);
    if (!file)
    {
        cerr << "Error opening file.\n";
        return;
    }

    string line;
    while (getline(file, line))
    {
        if (line.find("Type: SalaryIncome") != string::npos)
        {
            double amt, salary, bonus;
            string dt, cat, desc, src, freq, pay;

            getline(file, line); amt = stod(line.substr(line.find(":") + 1));
            getline(file, line); dt = line.substr(line.find(":") + 2);
            getline(file, line); cat = line.substr(line.find(":") + 2);
            getline(file, line); desc = line.substr(line.find(":") + 2);
            getline(file, line); src = line.substr(line.find(":") + 2);
            getline(file, line); freq = line.substr(line.find(":") + 2);
            getline(file, line); pay = line.substr(line.find(":") + 2);
            getline(file, line); salary = stod(line.substr(line.find(":") + 1));
            getline(file, line); bonus = stod(line.substr(line.find(":") + 1));

            transactions.push_back(new SalaryIncome(amt, dt, cat, desc, src, freq, pay, salary, bonus));
        }
        // Add more cases for other transaction types
    }
}

// ===== Main Function =====
int main()
{
    vector<Transaction*> transactions;

    loadTransactions("transactions.txt", transactions);

    double total = 0;
    for (const auto&t : transactions) {
    t->display();
    total += t->calculateAnnualTotal();
}

cout << "Total Annual Financial Flow: " << total << endl;

for (auto & t : transactions) delete t;

return 0;
}

