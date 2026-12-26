#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findMatrix(vector<int>& nums) {
        vector<vector<int>> rows;
        for (int x : nums) {
            bool joined = false;
            for (auto& row : rows) {
                if (find(row.begin(), row.end(), x) == row.end()) {
                    row.push_back(x);
                    joined = true;
                    break;
                }
            }
            if (!joined) rows.push_back({x});
        }
        return rows;
    }
};
