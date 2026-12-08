#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumChanges(string s, int k) {
        const int INF = 1000000000;
        int n = s.size();
        // cost[l][r] is the fewest changes that make the piece s[l..r-1] a semi-palindrome.
        vector<vector<int>> cost(n + 1, vector<int>(n + 1, INF));
        for (int l = 0; l < n; l++) {
            for (int r = l + 2; r <= n; r++) {
                int length = r - l;
                int best = INF;
                for (int d = 1; d < length; d++) {
                    if (length % d != 0) continue;
                    int m = length / d;
                    int changes = 0;
                    for (int g = 0; g < d; g++) {
                        for (int t = 0; t < m / 2; t++) {
                            if (s[l + g + t * d] != s[l + g + (m - 1 - t) * d]) changes++;
                        }
                    }
                    best = min(best, changes);
                }
                cost[l][r] = best;
            }
        }
        vector<int> prev(n + 1, INF);
        prev[0] = 0;
        for (int piece = 0; piece < k; piece++) {
            vector<int> cur(n + 1, INF);
            for (int i = 1; i <= n; i++) {
                for (int p = 0; p < i; p++) {
                    if (prev[p] >= INF || cost[p][i] >= INF) continue;
                    cur[i] = min(cur[i], prev[p] + cost[p][i]);
                }
            }
            prev = cur;
        }
        return prev[n];
    }
};
