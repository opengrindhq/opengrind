#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRemainingLength(vector<int>& nums) {
        int n = nums.size();
        vector<vector<bool>> rem(n + 1, vector<bool>(n + 1, false));
        vector<vector<bool>> g(n + 1, vector<bool>(n + 1, false));
        for (int l = 0; l <= n; l++) rem[l][l] = true;
        for (int len = 3; len <= n; len++) {
            for (int l = 0; l + len <= n; l++) {
                int r = l + len;
                int a = nums[l], b = nums[r - 1];
                bool ok = false;
                for (int m = l + 1; m < r - 1 && !ok; m++)
                    ok = 2 * nums[m] == a + b && rem[l + 1][m] && rem[m + 1][r - 1];
                g[l][r] = ok;
            }
            for (int l = 0; l + len <= n; l++) {
                int r = l + len;
                bool ok = false;
                for (int p = l + 3; p <= r && !ok; p++)
                    ok = g[l][p] && rem[p][r];
                rem[l][r] = ok;
            }
        }
        vector<int> kept(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            kept[i] = kept[i - 1] + 1;
            for (int j = 0; j < i; j++)
                if (rem[j][i]) kept[i] = min(kept[i], kept[j]);
        }
        return kept[n];
    }
};
