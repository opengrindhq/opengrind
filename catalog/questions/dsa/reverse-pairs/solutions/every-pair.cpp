#include <vector>
using namespace std;

class Solution {
public:
    int reversePairs(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                long long twice = 2LL * nums[j];  // twice an int may not fit in an int
                if (nums[i] > twice) count++;
            }
        }
        return count;
    }
};
