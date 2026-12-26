#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& colors) {
        int n = colors.size();
        int best = 0;
        for (int j = n - 1; j >= 0; j--) {
            if (colors[j] != colors[0]) {
                int gap = j;
                best = max(best, gap);
                break;
            }
        }
        for (int i = 0; i < n; i++) {
            if (colors[i] != colors[n - 1]) {
                int gap = n - 1 - i;
                best = max(best, gap);
                break;
            }
        }
        return best;
    }
};
