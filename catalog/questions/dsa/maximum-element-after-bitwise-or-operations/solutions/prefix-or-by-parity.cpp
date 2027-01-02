#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAfterOr(vector<int>& a) {
        int orByParity[2] = {0, 0};
        int best = 0;
        for (int i = 0; i < (int)a.size(); i++) {
            int carried = orByParity[i % 2];
            int reach = carried | a[i];
            orByParity[i % 2] = reach;
            best = max(best, reach);
        }
        return best;
    }
};
