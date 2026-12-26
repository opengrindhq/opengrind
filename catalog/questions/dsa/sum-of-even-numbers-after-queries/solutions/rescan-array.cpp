#include <vector>

using namespace std;

class Solution {
public:
    vector<int> sumEvenAfterQueries(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> result;
        result.reserve(queries.size());
        for (const auto& q : queries) {
            int val = q[0];
            int idx = q[1];
            nums[idx] += val;
            int total = 0;
            for (int x : nums) {
                if (x % 2 == 0) {
                    total += x;
                }
            }
            result.push_back(total);
        }
        return result;
    }
};
