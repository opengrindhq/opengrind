#include <cctype>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Spreadsheet {
    // Only cells that were set are stored; every other cell reads as 0.
    unordered_map<string, int> cells;

public:
    Spreadsheet(int rows) {}

    void setCell(string cell, int value) {
        cells[cell] = value;
    }

    void resetCell(string cell) {
        cells.erase(cell);
    }

    int getValue(string formula) {
        // Drop the "=", then split "X+Y" into its two terms.
        size_t plus = formula.find('+');
        vector<string> terms = {formula.substr(1, plus - 1), formula.substr(plus + 1)};
        int total = 0;
        for (const string& term : terms) {
            int number = 0;
            if (isdigit(term[0])) {
                number = stoi(term);
            } else {
                auto it = cells.find(term);
                if (it != cells.end()) number = it->second;
            }
            total += number;
        }
        return total;
    }
};
