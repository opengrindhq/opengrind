#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int captureForts(vector<int>& forts) {
        int best = 0;
        int last = -1;
        for (int i = 0; i < (int)forts.size(); i++) {
            if (forts[i] == 0) {
                continue;
            }
            if (last >= 0 && forts[last] != forts[i]) {
                best = max(best, i - last - 1);
            }
            last = i;
        }
        return best;
    }
};
