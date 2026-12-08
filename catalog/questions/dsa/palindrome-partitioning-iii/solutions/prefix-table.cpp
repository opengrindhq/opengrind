#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int palindromePartition(string s, int k) {
        int n = s.size();
        vector<vector<int>> changes(n, vector<int>(n, 0));
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int inner = length > 2 ? changes[i + 1][j - 1] : 0;
                changes[i][j] = inner + (s[i] != s[j] ? 1 : 0);
            }
        }
        const int INF = 1000000;
        vector<int> best(n + 1, INF);
        for (int i = 1; i <= n; i++) best[i] = changes[0][i - 1];
        for (int pieces = 2; pieces <= k; pieces++) {
            vector<int> next(n + 1, INF);
            for (int i = pieces; i <= n; i++) {
                for (int t = pieces - 1; t < i; t++) {
                    next[i] = min(next[i], best[t] + changes[t][i - 1]);
                }
            }
            best = next;
        }
        return best[n];
    }
};
