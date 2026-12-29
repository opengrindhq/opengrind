#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minArrayLength(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> best(n + 1);  // best[i]: the shortest length the first i numbers can reach
        for (int i = 0; i <= n; i++) best[i] = i;
        int start = 0;  // where the last group of this best plan begins
        for (int i = 1; i <= n; i++) {
            long long product = 1;
            for (int j = i - 1; j >= 0; j--) {
                // Past k the exact product doesn't matter, so cap it. A zero still turns it into 0.
                product = min(product * nums[j], k + 1LL);
                bool fits = product <= k || j == i - 1;  // a number alone needs no move
                if (fits && best[j] + 1 <= best[i]) {
                    best[i] = best[j] + 1;
                    start = j;
                }
            }
        }
        return best[n];
    }
};
