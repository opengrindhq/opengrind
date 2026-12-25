#include <vector>
using namespace std;

class Solution {
public:
    int numberOfAlternatingGroups(vector<int>& colors, int k) {
        int n = colors.size();
        int count = 0;
        for (int start = 0; start < n; start++) {
            bool alternates = true;
            // A group of k tiles has k - 1 neighbour pairs.
            for (int t = 0; t < k - 1; t++) {
                int tile = (start + t) % n;
                int after = (start + t + 1) % n;
                if (colors[tile] == colors[after]) {
                    alternates = false;
                    break;
                }
            }
            if (alternates) {
                count++;
            }
        }
        return count;
    }
};
