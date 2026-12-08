#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        vector<int> values(nums);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int best = 0;
        size_t right = 0;
        for (size_t left = 0; left < values.size(); left++) {
            // Stretch the run to the right while its span still fits in n values.
            while (right < values.size() && values[right] - values[left] <= n - 1) right++;
            best = max(best, (int)(right - left));
        }
        return n - best;
    }
};
