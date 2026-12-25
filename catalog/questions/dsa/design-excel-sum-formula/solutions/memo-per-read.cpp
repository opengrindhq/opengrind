#include <map>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Excel {
    map<string, long long> plain;          // cell name -> number typed in
    map<string, vector<string>> formulas;  // cell name -> cells it names, one entry per time each is named

    long long valueOf(const string& cell, map<string, long long>& memo) {
        auto found = memo.find(cell);
        if (found != memo.end()) {
            long long seen = found->second;
            return seen;
        }
        if (formulas.count(cell)) {
            vector<long long> parts;
            for (const string& name : formulas[cell]) parts.push_back(valueOf(name, memo));
            memo[cell] = accumulate(parts.begin(), parts.end(), 0LL);
        } else {
            memo[cell] = plain.count(cell) ? plain[cell] : 0;
        }
        return memo[cell];
    }

public:
    Excel(int height, char width) {}

    void set(int row, char column, long long val) {
        string cell = column + to_string(row);
        formulas.erase(cell);
        plain[cell] = val;
    }

    long long get(int row, char column) {
        map<string, long long> memo;
        return valueOf(column + to_string(row), memo);
    }

    long long sum(int row, char column, vector<string>& numbers) {
        vector<string> named;
        for (const string& item : numbers) {
            size_t colon = item.find(':');
            if (colon != string::npos) {
                string first = item.substr(0, colon), last = item.substr(colon + 1);
                for (int r = stoi(first.substr(1)); r <= stoi(last.substr(1)); r++)
                    for (char c = first[0]; c <= last[0]; c++) named.push_back(c + to_string(r));
            } else {
                named.push_back(item);
            }
        }
        string cell = column + to_string(row);
        plain.erase(cell);
        formulas[cell] = named;
        map<string, long long> memo;
        return valueOf(cell, memo);
    }
};
