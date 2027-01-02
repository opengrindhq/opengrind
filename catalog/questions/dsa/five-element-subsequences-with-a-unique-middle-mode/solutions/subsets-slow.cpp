#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int subsequencesWithMiddleMode(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        long long total = 0;
        // Look at every choice of five positions and check its counts.
        for (int p = 0; p < n; p++) {
            for (int q = p + 1; q < n; q++) {
                for (int r = q + 1; r < n; r++) {
                    for (int s = r + 1; s < n; s++) {
                        for (int t = s + 1; t < n; t++) {
                            int five[5] = {nums[p], nums[q], nums[r], nums[s], nums[t]};
                            int middle = five[2];
                            int copies = 0;
                            int rival = 0;  // the highest count among the other values
                            for (int v : five) {
                                int same = 0;
                                for (int w : five) if (w == v) same++;
                                if (v == middle) copies = same;
                                else rival = max(rival, same);
                            }
                            if (copies > rival) total++;
                        }
                    }
                }
            }
        }
        return (int)(total % MOD);
    }
};
