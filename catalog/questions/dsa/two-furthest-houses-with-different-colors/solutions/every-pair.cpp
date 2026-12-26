#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& colors) {
        int n = colors.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            int widest = 0;
            for (int j = i + 1; j < n; j++) {
                if (colors[i] != colors[j]) {
                    widest = j - i;
                    best = max(best, widest);
                }
            }
        }
        return best;
    }
};
