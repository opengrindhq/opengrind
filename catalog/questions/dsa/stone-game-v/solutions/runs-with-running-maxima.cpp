#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameV(vector<int>& stoneValue) {
        int n = (int)stoneValue.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
        // best[l][r]: the most Alice can score from stone l to stone r.
        vector<vector<long long>> best(n, vector<long long>(n, 0));
        // leftTop[l][k]: the largest (left sum + best[l][k2]) over cut points k2 from l to k.
        vector<vector<long long>> leftTop(n, vector<long long>(n, 0));
        // rightTop[r][k + 1]: the largest (right sum + best[k2 + 1][r]) over cut points k2 from k to r - 1.
        vector<vector<long long>> rightTop(n, vector<long long>(n + 1, 0));
        for (int length = 1; length <= n; length++) {
            for (int l = 0; l + length - 1 < n; l++) {
                int r = l + length - 1;
                if (length > 1) {
                    long long total = prefix[r + 1] - prefix[l];
                    // Cut points below split leave a lighter left part; from split on it is at least half.
                    int lo = l, hi = r - 1;
                    while (lo < hi) {
                        int mid = (lo + hi) / 2;
                        if (2 * (prefix[mid + 1] - prefix[l]) >= total) {
                            hi = mid;
                        } else {
                            lo = mid + 1;
                        }
                    }
                    int split = lo;
                    if (2 * (prefix[split + 1] - prefix[l]) < total) split = r;
                    vector<long long> candidates;
                    if (split - 1 >= l) candidates.push_back(leftTop[l][split - 1]);
                    int firstHeavier = split;
                    if (split <= r - 1 && 2 * (prefix[split + 1] - prefix[l]) == total) {
                        long long leftSum = prefix[split + 1] - prefix[l];
                        long long rightSum = total - leftSum;
                        candidates.push_back(max(leftSum + best[l][split], rightSum + best[split + 1][r]));
                        firstHeavier = split + 1;
                    }
                    if (firstHeavier <= r - 1) candidates.push_back(rightTop[r][firstHeavier + 1]);
                    best[l][r] = *max_element(candidates.begin(), candidates.end());
                }
                long long score = prefix[r + 1] - prefix[l] + best[l][r];
                leftTop[l][r] = (r == l) ? score : max(leftTop[l][r - 1], score);
                rightTop[r][l] = max(rightTop[r][l + 1], score);
            }
        }
        return (int)best[0][n - 1];
    }
};
