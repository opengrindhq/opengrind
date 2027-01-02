#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> filterRows(vector<vector<string>>& rows, int column, string op, string value) {
        int i = 0;
        while (i < (int)rows.size()) {
            const string& cell = rows[i][column];
            bool keep;
            if (op == "EQ") keep = cell == value;
            else if (op == "LT") keep = cell < value;
            else if (op == "GT") keep = cell > value;
            else keep = cell.find(value) != string::npos;
            if (keep) {
                i++;
            } else {
                int moved = (int)rows.size() - 1 - i;
                // Close the gap: every later row moves one place forward.
                for (int j = i; j < i + moved; j++) rows[j] = move(rows[j + 1]);
                rows.pop_back();
            }
        }
        return move(rows);
    }
};
