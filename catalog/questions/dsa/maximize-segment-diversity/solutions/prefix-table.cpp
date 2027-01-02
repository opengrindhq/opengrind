#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDiversity(vector<int>& values, int k) {
        int n = values.size();
        // distinct[start][i] is the number of different values in values[start..i-1].
        vector<vector<int>> distinct(n + 1, vector<int>(n + 1, 0));
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;
            for (int i = start + 1; i <= n; i++) {
                int value = values[i - 1];
                seen.insert(value);
                int score = (int)seen.size();
                distinct[start][i] = score;
            }
        }
        // best[i] is the best total for the first i values, or -1 if they can't be split into the parts so far.
        vector<int> best(n + 1, -1);
        best[0] = 0;
        for (int part = 1; part <= k; part++) {
            vector<int> fewer = best;  // the same totals with one part fewer
            best.assign(n + 1, -1);
            for (int i = 1; i <= n; i++) {
                // The newest part is values[start..i-1].
                for (int start = 0; start < i; start++) {
                    if (fewer[start] >= 0) {
                        int total = fewer[start] + distinct[start][i];
                        best[i] = max(best[i], total);
                    }
                }
            }
        }
        return best[n];
    }
};
