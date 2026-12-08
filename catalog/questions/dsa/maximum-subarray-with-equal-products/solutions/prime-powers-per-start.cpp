#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<int>& nums) {
        const int primes[4] = {2, 3, 5, 7};
        int n = nums.size();
        // powers[i][k] is the power of primes[k] inside nums[i].
        vector<array<int, 4>> powers(n);
        for (int i = 0; i < n; i++) {
            for (int k = 0; k < 4; k++) {
                int x = nums[i], e = 0;
                while (x % primes[k] == 0) {
                    x /= primes[k];
                    e++;
                }
                powers[i][k] = e;
            }
        }

        int best = 0;
        for (int start = 0; start < n; start++) {
            array<int, 4> total{}, high{}, low;
            low.fill(100);
            for (int end = start; end < n; end++) {
                bool balanced = true;
                for (int k = 0; k < 4; k++) {
                    int e = powers[end][k];
                    total[k] += e;
                    high[k] = max(high[k], e);
                    low[k] = min(low[k], e);
                    if (total[k] != high[k] + low[k]) balanced = false;
                }
                if (balanced) best = max(best, end - start + 1);
            }
        }
        return best;
    }
};
