#include <vector>
using namespace std;

class Solution {
public:
    int findKOr(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> group(k);  // k positions, left to right
        for (int j = 0; j < k; j++) group[j] = j;
        int result = 0;
        while (true) {
            int common = nums[group[0]];
            for (int i : group) {
                common &= nums[i];  // keeps only the bits every member has
            }
            result |= common;
            // Move on to the next group: step the last position that still has room.
            int j = k - 1;
            while (j >= 0 && group[j] == n - k + j) j--;
            if (j < 0) return result;
            group[j]++;
            for (int m = j + 1; m < k; m++) group[m] = group[m - 1] + 1;
        }
    }
};
