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
        for (auto& [key, spots] : positions) {
            if (spots.size() > 1) {
                vector<int> row = {key};
                row.insert(row.end(), spots.begin(), spots.end());
                rows.push_back(row);
            }
        }
        return rows;
    }
};
