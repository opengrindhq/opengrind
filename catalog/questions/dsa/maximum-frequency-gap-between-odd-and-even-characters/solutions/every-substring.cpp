#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(string s, int k) {
        int best = -1000000000;
        int n = s.size();
        for (int start = 0; start < n; start++) {
            vector<int> counts(5, 0);
            for (int end = start; end < n; end++) {
                counts[s[end] - '0']++;
                if (end - start + 1 < k) continue;
                // Every odd-count digit against every even-count digit (a zero count is even).
                for (int a = 0; a < 5; a++) {
                    if (counts[a] % 2 == 1) {
                        for (int b = 0; b < 5; b++) {
                            if (counts[b] % 2 == 0) {
                                best = max(best, counts[a] - counts[b]);
                            }
                        }
                    }
                }
            }
        }
        return best;
    }
};
