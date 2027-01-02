#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAfterOr(vector<int>& a) {
        int best = 0;
        for (int i = 0; i < (int)a.size(); i++) {
            int reach = 0;
            for (int j = i % 2; j <= i; j += 2) {
                reach |= a[j];
            }
            best = max(best, reach);
        }
        return best;
    }
};
