#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int largestVariance(string s) {
        int best = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            vector<int> counts(26, 0);
            for (int end = start; end < n; end++) {
                counts[s[end] - 'a']++;
                // The largest gap between two letters that occur is the most of one minus the least of another.
                int most = 0;
                int least = n;
                for (int k : counts) {
                    if (k == 0) continue;
                    most = max(most, k);
                    least = min(least, k);
                }
                int gap = most - least;
                best = max(best, gap);
            }
        }
        return best;
    }
};
