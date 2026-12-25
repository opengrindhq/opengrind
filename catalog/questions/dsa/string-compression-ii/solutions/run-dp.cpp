#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int getLengthOfOptimalCompression(string s, int k) {
        int n = s.size();
        const int INF = 1000000;
        // best[i][left]: shortest encoding of s[i:] when at most `left` more letters may be deleted.
        vector<vector<int>> best(n + 1, vector<int>(k + 1, 0));
        for (int i = n - 1; i >= 0; i--) {
            for (int left = 0; left <= k; left++) {
                int drop = left > 0 ? best[i + 1][left - 1] : INF;
                int keep = INF;
                if (n - i <= left) {
                    best[i][left] = 0;
                    continue;
                }
                int same = 0, diff = 0;
                for (int j = i; j < n; j++) {
                    if (s[j] == s[i]) {
                        same++;
                    } else {
                        diff++;
                        if (diff > left) break;
                    }
                    int runCost = encodedLength(same);
                    int rest = best[j + 1][left - diff];
                    keep = min(keep, runCost + rest);
                }
                best[i][left] = min(drop, keep);
            }
        }
        return best[0][k];
    }

private:
    // A single letter is written alone; a longer run adds its count in decimal.
    static int encodedLength(int count) {
        if (count == 1) return 1;
        return 1 + (int)to_string(count).size();
    }
};
