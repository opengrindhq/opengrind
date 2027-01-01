#include <vector>
#include <numeric>
#include <algorithm>
using namespace std;

class Solution {
public:
    int subsequencePairCount(vector<int>& nums) {
        const int MOD = 1000000007;
        int top = *max_element(nums.begin(), nums.end());
        // ways[a][b] is how many splits so far give the first side GCD a and the second GCD b. 0 is an empty side.
        vector<vector<int>> ways(top + 1, vector<int>(top + 1, 0));
        ways[0][0] = 1;
        for (int x : nums) {
            vector<vector<int>> before = ways;  // ways starts as a copy: x is left out
            vector<int> with_x(top + 1);
            for (int a = 0; a <= top; a++) with_x[a] = std::gcd(a, x);
            for (int a = 0; a <= top; a++) {
                for (int b = 0; b <= top; b++) {
                    int count = before[a][b];
                    if (count == 0) continue;
                    int new_a = with_x[a], new_b = with_x[b];
                    ways[new_a][b] = (ways[new_a][b] + count) % MOD;  // x joins the first side
                    ways[a][new_b] = (ways[a][new_b] + count) % MOD;  // x joins the second side
                }
            }
        }
        int total = 0;
        for (int g = 1; g <= top; g++) total = (total + ways[g][g]) % MOD;
        return total;
    }
};
