#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Excel {
    // A plain cell holds a number. A formula holds the cells it names, one entry for each time a cell is named.
    map<pair<int, int>, long long> plain;
    map<pair<int, int>, vector<pair<int, int>>> formulas;

    long long valueOf(pair<int, int> cell, map<pair<int, int>, long long>& memo) {
        auto seen = memo.find(cell);
        if (seen != memo.end()) return seen->second;
        long long total = 0;
        auto f = formulas.find(cell);
        if (f != formulas.end()) {
            for (auto c : f->second) total += valueOf(c, memo);
        } else {
            auto p = plain.find(cell);
            if (p != plain.end()) total = p->second;
        }
        memo[cell] = total;
        return total;
    }

    static pair<int, int> at(const string& name) {
        return {stoi(name.substr(1)), name[0] - 'A' + 1};
    }

public:
    Excel(int height, char width) {}

    void set(int row, char column, long long val) {
        pair<int, int> cell = {row, column - 'A' + 1};
        formulas.erase(cell);
        plain[cell] = val;
    }

    long long get(int row, char column) {
        map<pair<int, int>, long long> memo;
        return valueOf({row, column - 'A' + 1}, memo);
    }

    long long sum(int row, char column, vector<string>& numbers) {
        vector<pair<int, int>> named;
        for (const string& item : numbers) {
            size_t colon = item.find(':');
            if (colon == string::npos) {
                named.push_back(at(item));
            } else {
                pair<int, int> a = at(item.substr(0, colon));
                pair<int, int> b = at(item.substr(colon + 1));
                for (int r = a.first; r <= b.first; r++)
                    for (int c = a.second; c <= b.second; c++) named.push_back({r, c});
            }
        }
        pair<int, int> cell = {row, column - 'A' + 1};
        plain.erase(cell);
        formulas[cell] = named;
        map<pair<int, int>, long long> memo;
        return valueOf(cell, memo);
    }
};
