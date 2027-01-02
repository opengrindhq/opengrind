#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> groupDuplicateIndices(vector<int>& nums) {
        set<int> values(nums.begin(), nums.end());
        vector<vector<int>> rows;
        for (int value : values) {
            vector<int> positions;
            for (int i = 0; i < (int)nums.size(); i++) {
                if (nums[i] == value) positions.push_back(i);
            }
            if (positions.size() > 1) {
                vector<int> row = {value};
                row.insert(row.end(), positions.begin(), positions.end());
                rows.push_back(row);
            }
        }
        return rows;
    }
};
