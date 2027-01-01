#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfSubsequences(vector<int>& nums) {
        int n = nums.size();
        long long count = 0;
        for (int p = 0; p < n; p++) {
            for (int q = p + 2; q < n; q++) {
                for (int r = q + 2; r < n; r++) {
                    for (int s = r + 2; s < n; s++) {
                        int outer = nums[p] * nums[r];
                        int inner = nums[q] * nums[s];
                        if (outer == inner) {
                            count++;
                        }
                    }
                }
            }
        }
        return count;
    }
};
