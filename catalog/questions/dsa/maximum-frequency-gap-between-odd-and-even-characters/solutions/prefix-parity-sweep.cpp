#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(string s, int k) {
        int n = s.size();
        // counts[c][i] is how many times digit c appears in s[0..i-1].
        vector<vector<int>> counts(5, vector<int>(n + 1, 0));
        for (int c = 0; c < 5; c++) {
            for (int i = 0; i < n; i++) {
                counts[c][i + 1] = counts[c][i] + (s[i] - '0' == c ? 1 : 0);
            }
        }
        const int NEVER = 1000000000;
        int best = -NEVER;
        for (int a = 0; a < 5; a++) {
            for (int b = 0; b < 5; b++) {
                if (a == b) continue;
                const vector<int>& ca = counts[a];
                const vector<int>& cb = counts[b];
                // lowest[state]: least count(a) - count(b) over start positions, at least k back, with that parity state.
                vector<int> lowest(4, NEVER);
                for (int j = k; j <= n; j++) {
                    int i = j - k;
                    int startState = (ca[i] & 1) * 2 + (cb[i] & 1);
                    lowest[startState] = min(lowest[startState], ca[i] - cb[i]);
                    // Odd count of a and even count of b: opposite parity for a, same parity for b.
                    int need = (1 - (ca[j] & 1)) * 2 + (cb[j] & 1);
                    if (lowest[need] < NEVER) {
                        best = max(best, ca[j] - cb[j] - lowest[need]);
                    }
                }
            }
        }
        return best;
    }
};
