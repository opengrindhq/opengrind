#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        int ops = 0;
        while (values[0] < k) {
            long long x = values[0], y = values[1];
            long long merged = 2 * x + y;
            vector<long long> changed(values.begin() + 2, values.end());
            changed.push_back(merged);
            sort(changed.begin(), changed.end());
            values = changed;
            ops++;
        }
        return ops;
    }
};
