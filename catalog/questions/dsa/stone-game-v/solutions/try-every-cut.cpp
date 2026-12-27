#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameV(vector<int>& stoneValue) {
        int n = (int)stoneValue.size();
        prefix.assign(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
        memo.assign(n, vector<long long>(n, -1));
        return (int)solve(0, n - 1);
    }

private:
    vector<long long> prefix;
    vector<vector<long long>> memo;

    // The most Alice can still score when stones l to r are left.
    long long solve(int l, int r) {
        if (l == r) return 0;
        if (memo[l][r] == -1) {
            long long most = 0;
            for (int k = l; k < r; k++) {
                // Cut after stone k.
                long long left = prefix[k + 1] - prefix[l];
                long long right = prefix[r + 1] - prefix[k + 1];
                long long leftLater = solve(l, k);
                long long rightLater = solve(k + 1, r);
                long long option;
                if (left < right) {
                    option = left + leftLater;
                } else if (left > right) {
                    option = right + rightLater;
                } else {
                    option = max(left + leftLater, right + rightLater);
                }
                most = max(most, option);
            }
            memo[l][r] = most;
        }
        return memo[l][r];
    }
};
