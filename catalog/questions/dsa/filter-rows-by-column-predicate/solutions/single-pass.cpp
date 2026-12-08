#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> filterRows(vector<vector<string>>& rows, int column, string op, string value) {
        vector<vector<string>> result;
        for (auto& row : rows) {
            const string& cell = row[column];
            bool keep;
            if (op == "EQ") keep = cell == value;
            else if (op == "LT") keep = cell < value;
            else if (op == "GT") keep = cell > value;
            else keep = cell.find(value) != string::npos;
            if (keep) result.push_back(row);
        }
        return result;
    }
};
