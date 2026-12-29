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
            if (last >= 0) {
                int gap = i - last - 1;
                int captured = 0;
                if (forts[last] != forts[i]) {
                    captured = gap;
                }
                best = max(best, captured);
            }
            last = i;
        }
        return best;
    }
};
