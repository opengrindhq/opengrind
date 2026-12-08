#include <vector>

using namespace std;

class Solution {
public:
    vector<int> sumEvenAfterQueries(vector<int>& nums, vector<vector<int>>& queries) {
        int even_sum = 0;
        for (int x : nums) {
            if (x % 2 == 0) {
                even_sum += x;
            }
        }

        vector<int> result;
        result.reserve(queries.size());

        for (const auto& q : queries) {
            int val = q[0];
            int idx = q[1];
            int old_val = nums[idx];

            if (old_val % 2 == 0) {
                even_sum -= old_val;
            }

            int new_val = old_val + val;
            nums[idx] = new_val;

            if (new_val % 2 == 0) {
                even_sum += new_val;
            }

            result.push_back(even_sum);
        }

        return result;
    }
};
