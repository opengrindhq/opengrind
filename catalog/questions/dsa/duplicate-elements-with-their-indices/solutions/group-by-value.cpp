#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> groupDuplicateIndices(vector<int>& nums) {
        map<int, vector<int>> positions;
        for (int i = 0; i < (int)nums.size(); i++) {
            positions[nums[i]].push_back(i);
        }
        vector<vector<int>> rows;
        for (auto& entry : positions) {
            if (entry.second.size() > 1) {
                vector<int> row = {entry.first};
                row.insert(row.end(), entry.second.begin(), entry.second.end());
                rows.push_back(row);
            }
        }
        return rows;
    }
};
