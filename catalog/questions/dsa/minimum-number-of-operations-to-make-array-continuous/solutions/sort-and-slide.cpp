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
            int low = values[left];
            int high = low + n - 1;  // n numbers in a row, counting low itself
            // A later start reaches at least as far, so right carries on from where it was.
            while (right < values.size() && values[right] <= high) right++;
            int kept = right - left;
            best = max(best, kept);
        }
        return n - best;
    }
};
