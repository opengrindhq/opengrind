#include <vector>
using namespace std;

class Solution {
public:
    int numberOfAlternatingGroups(vector<int>& colors, int k) {
        int n = colors.size();
        int count = 0, run = 0;
        // Walk past the end of the ring too, so the groups that wrap around are seen whole.
        for (int i = 0; i < n + k - 1; i++) {
            int tile = i % n;
            if (i > 0 && colors[tile] != colors[(i - 1) % n]) {
                run++;
            } else {
                run = 1;
            }
            if (i >= k - 1 && run >= k) {
                count++;
            }
        }
        return count;
    }
};
