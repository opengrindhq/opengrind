#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDiagonalOrder(vector<vector<int>>& nums) {
        vector<vector<int>> buckets;
        for (int i = 0; i < (int)nums.size(); i++) {
            for (int j = 0; j < (int)nums[i].size(); j++) {
                int value = nums[i][j];
                int d = i + j;
                if (d == (int)buckets.size()) {
                    buckets.push_back({});
                }
                buckets[d].push_back(value);
            }
        }
        vector<int> out;
        for (const auto& bucket : buckets) {
            for (int k = (int)bucket.size() - 1; k >= 0; k--) {
                out.push_back(bucket[k]);
            }
        }
        return out;
    }
};
