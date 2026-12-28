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
        return canFinish(bottom, tops);
    }

private:
    // Can this row be built up to a single block?
    bool canFinish(const string& row, map<string, vector<char>>& tops) {
        if (row.size() == 1) return true;
        return buildAbove(row, 0, "", tops);
    }

    // Chooses the block for each pair of the row in turn, then checks the row that results.
    bool buildAbove(const string& row, size_t i, const string& above, map<string, vector<char>>& tops) {
        if (i == row.size() - 1) return canFinish(above, tops);
        vector<char> options = tops[row.substr(i, 2)];
        for (char top : options) {
            if (buildAbove(row, i + 1, above + top, tops)) return true;
        }
        return false;
    }
};
