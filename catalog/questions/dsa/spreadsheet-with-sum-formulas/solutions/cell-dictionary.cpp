#include <cctype>
#include <string>
#include <unordered_map>
using namespace std;

class Spreadsheet {
    // Only cells that were set are stored; every other cell reads as 0.
    unordered_map<string, int> cells;

    int term(const string& t) {
        if (isdigit(t[0])) return stoi(t);
        auto it = cells.find(t);
        return it == cells.end() ? 0 : it->second;
    }

public:
    Spreadsheet(int rows) {}

    void setCell(string cell, int value) {
        cells[cell] = value;
    }

    void resetCell(string cell) {
        cells.erase(cell);
    }

    int getValue(string formula) {
        size_t plus = formula.find('+', 1);
        return term(formula.substr(1, plus - 1)) + term(formula.substr(plus + 1));
    }
};
