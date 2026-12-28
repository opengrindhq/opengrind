#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int validSubarraySize(vector<int>& nums, int threshold) {
        int best = -1;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int smallest = nums[i];
            for (int j = i; j < n; j++) {
                smallest = min(smallest, nums[j]);
                int size = j - i + 1;
                long long product = (long long)smallest * size;
                if (product > threshold) best = max(best, size);
            }
        }
        return best;
    }
};
