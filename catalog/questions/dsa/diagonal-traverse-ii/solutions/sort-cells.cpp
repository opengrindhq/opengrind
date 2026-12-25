#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDiagonalOrder(vector<vector<int>>& nums) {
        vector<array<int, 3>> cells;
        for (int i = 0; i < (int)nums.size(); i++) {
            for (int j = 0; j < (int)nums[i].size(); j++) {
                int value = nums[i][j];
                cells.push_back({i + j, -i, value});
            }
        }
        sort(cells.begin(), cells.end());
        vector<int> out;
        for (const auto& [d, rowKey, value] : cells) {
            out.push_back(value);
        }
        return out;
    }
};
