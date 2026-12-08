#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& a, vector<int>& b) {
        const long long NONE = -(1LL << 60);
        long long best[5] = {0, NONE, NONE, NONE, NONE};
        for (int y : b) {
            for (int k = 4; k >= 1; k--) {
                if (best[k - 1] != NONE) {
                    best[k] = max(best[k], best[k - 1] + (long long)a[k - 1] * y);
                }
            }
        }
        return best[4];
    }
};
