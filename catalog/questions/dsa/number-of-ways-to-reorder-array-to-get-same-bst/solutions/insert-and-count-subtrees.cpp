#include <vector>
using namespace std;

class Solution {
public:
    int numOfWays(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        // Pascal's triangle of binomial coefficients modulo MOD.
        vector<vector<long long>> C(n + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i <= n; i++) {
            C[i][0] = 1;
            for (int j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
        }
        // Values are 1..n, so index children by value; 0 means no child.
        vector<int> left(n + 1, 0), right(n + 1, 0);
        int root = nums[0];
        for (int idx = 1; idx < n; idx++) {
            int v = nums[idx];
            int cur = root;
            while (true) {
                if (v < cur) {
                    if (left[cur]) cur = left[cur];
                    else { left[cur] = v; break; }
                } else {
                    if (right[cur]) cur = right[cur];
                    else { right[cur] = v; break; }
                }
            }
        }
        vector<int> size(n + 1, 0);
        long long ways = 1;
        for (int idx = n - 1; idx >= 0; idx--) {
            int node = nums[idx];
            int a = left[node] ? size[left[node]] : 0;
            int b = right[node] ? size[right[node]] : 0;
            size[node] = a + b + 1;
            long long mixes = C[a + b][a]; // choose which a of the a + b places the left values take
            ways = ways * mixes % MOD;
        }
        return (int)((ways - 1 + MOD) % MOD);
    }
};
