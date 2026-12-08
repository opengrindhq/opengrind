#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool pyramidTransition(string bottom, vector<string>& allowed) {
        map<string, vector<char>> tops;
        for (const string& pattern : allowed) {
            tops[pattern.substr(0, 2)].push_back(pattern[2]);
        }
        map<string, bool> memo;
        return canFinish(bottom, tops, memo);
    }

private:
    bool canFinish(const string& row, map<string, vector<char>>& tops, map<string, bool>& memo) {
        if (row.size() == 1) return true;
        auto known = memo.find(row);
        if (known != memo.end()) return known->second;
        bool result = buildAbove(row, 0, "", tops, memo);
        memo[row] = result;
        return result;
    }

    // Chooses the block for each pair of the row in turn, then checks the row that results.
    bool buildAbove(const string& row, size_t i, const string& above,
                    map<string, vector<char>>& tops, map<string, bool>& memo) {
        if (i == row.size() - 1) return canFinish(above, tops, memo);
        vector<char> options = tops[row.substr(i, 2)];
        for (char top : options) {
            if (buildAbove(row, i + 1, above + top, tops, memo)) return true;
        }
        return false;
    }
};
