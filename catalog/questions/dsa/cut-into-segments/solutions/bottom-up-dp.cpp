#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSegments(int n, int x, int y, int z) {
        vector<int> best(n + 1, -1);
        best[0] = 0;
        for (int len = 1; len <= n; len++) {
            for (int piece : {x, y, z}) {
                if (piece <= len && best[len - piece] >= 0)
                    best[len] = max(best[len], best[len - piece] + 1);
            }
        }
        return best[n];
    }
};
