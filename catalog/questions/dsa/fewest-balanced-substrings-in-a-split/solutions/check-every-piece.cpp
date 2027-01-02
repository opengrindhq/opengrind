#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestBalancedPieces(string s) {
        int n = s.size();
        // best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
        vector<int> best(n + 1, n);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                // Count the letters of the last piece, from start up to, not including, end, from scratch.
                int counts[26] = {0};
                for (int i = start; i < end; i++) counts[s[i] - 'a']++;
                int least = n;
                int most = 0;
                for (int count : counts) {
                    if (count > 0) least = min(least, count);
                    most = max(most, count);
                }
                if (least == most) {
                    int pieces = best[start] + 1;
                    best[end] = min(best[end], pieces);
                }
            }
        }
        return best[n];
    }
};
