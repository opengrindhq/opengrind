#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSegments(int n, int x, int y, int z) {
        vector<int> best(n + 1, -1);  // -1 marks a length that can't be cut exactly
        best[0] = 0;
        for (int length = 1; length <= n; length++) {
            int most = -1;
            for (int piece : {x, y, z}) {
                if (piece <= length) {
                    int left = length - piece;
                    if (best[left] >= 0) {
                        most = max(most, best[left] + 1);
                    }
                }
            }
            best[length] = most;
        }
        return best[n];
    }
};
