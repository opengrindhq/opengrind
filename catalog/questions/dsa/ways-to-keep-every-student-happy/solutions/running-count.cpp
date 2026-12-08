#include <vector>
using namespace std;

class Solution {
public:
    int countWays(vector<int>& nums) {
        int n = nums.size();
        vector<int> freq(n + 1, 0);
        for (int x : nums) {
            freq[x]++;
        }
        int ways = 0, below = 0;
        for (int k = 0; k <= n; k++) {
            if (freq[k] == 0 && below == k) {
                ways++;
            }
            below += freq[k];
        }
        return ways;
    }
};
