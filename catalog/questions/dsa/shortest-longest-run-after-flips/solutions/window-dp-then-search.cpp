#include <algorithm>
#include <deque>
#include <string>
#include <vector>
using namespace std;

// Fewest flips so that every run in the result is at most `limit` long.
static int flipsForLimit(const string& s, int limit) {
    int n = s.size();
    // mis[v][k]: how many of the first k characters differ from v.
    vector<vector<int>> mis(2, vector<int>(n + 1, 0));
    for (int k = 0; k < n; k++) {
        mis[0][k + 1] = mis[0][k] + (s[k] == '1');
        mis[1][k + 1] = mis[1][k] + (s[k] == '0');
    }
    // dp[v][i]: fewest flips for the first i characters, when the last block has value v.
    vector<vector<int>> dp(2, vector<int>(n + 1, 0));
    // key[v][a] = dp[1 - v][a] - mis[v][a], for a block that starts at a and has value v.
    vector<vector<int>> key(2, vector<int>(n + 1, 0));
    deque<int> window[2];
    window[0].push_back(0);
    window[1].push_back(0);
    for (int i = 1; i <= n; i++) {
        int a = i - 1;
        for (int v = 0; v < 2; v++) {
            if (a > 0) {
                key[v][a] = dp[1 - v][a] - mis[v][a];
                while (!window[v].empty() && key[v][window[v].back()] >= key[v][a]) window[v].pop_back();
                window[v].push_back(a);
            }
            while (window[v].front() < i - limit) window[v].pop_front();
            dp[v][i] = mis[v][i] + key[v][window[v].front()];
        }
    }
    return min(dp[0][n], dp[1][n]);
}

class Solution {
public:
    int minLength(string s, int numOps) {
        // Fewer flips are needed as the limit grows, so binary search the smallest affordable limit.
        int lo = 1, hi = s.size();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (flipsForLimit(s, mid) <= numOps) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
