#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(string s) {
        int n = (int)s.size();
        // fromLeft[i]: least time for the first i cars. Car i leaves by the left end, and then so does
        // every car before it, or it doesn't, and then it costs 2 with illegal goods and 0 without.
        vector<int> fromLeft(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            int payLeft = s[i - 1] == '1' ? 2 : 0;
            int takeLeft = i;
            int addLeft = fromLeft[i - 1] + payLeft;
            fromLeft[i] = min(takeLeft, addLeft);
        }
        // fromRight[j]: the same for the last j cars, which can leave by the right end.
        vector<int> fromRight(n + 1, 0);
        for (int j = 1; j <= n; j++) {
            int payRight = s[n - j] == '1' ? 2 : 0;
            int takeRight = j;
            int addRight = fromRight[j - 1] + payRight;
            fromRight[j] = min(takeRight, addRight);
        }
        // Cut the train after `cut` cars and add the two parts.
        int best = fromRight[n];
        for (int cut = 0; cut <= n; cut++) {
            int left = fromLeft[cut];
            int right = fromRight[n - cut];
            int total = left + right;
            best = min(best, total);
        }
        return best;
    }
};
