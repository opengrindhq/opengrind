#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAfterOr(vector<int>& a) {
        int orByParity[2] = {0, 0};
        int best = 0;
        for (int i = 0; i < (int)a.size(); i++) {
            orByParity[i % 2] |= a[i];
            best = max(best, orByParity[i % 2]);
        }
        return best;
    }
};
