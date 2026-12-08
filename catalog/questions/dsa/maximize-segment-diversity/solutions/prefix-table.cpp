#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDiversity(vector<int>& values, int k) {
        int n = values.size();
        vector<vector<int>> distinct(n + 1, vector<int>(n + 1, 0));
        for (int j = 0; j < n; j++) {
            unordered_set<int> seen;
            for (int i = j; i < n; i++) {
                seen.insert(values[i]);
                distinct[j][i + 1] = (int)seen.size();
            }
        }
        vector<int> best(n + 1, -1);
        best[0] = 0;
        for (int step = 0; step < k; step++) {
            vector<int> nxt(n + 1, -1);
            for (int i = 1; i <= n; i++) {
                for (int j = 0; j < i; j++) {
                    if (best[j] >= 0) {
                        nxt[i] = max(nxt[i], best[j] + distinct[j][i]);
                    }
                }
            }
            best = nxt;
        }
        return best[n];
    }
};
