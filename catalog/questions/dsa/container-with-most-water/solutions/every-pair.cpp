#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxWater(vector<int>& heights) {
        int best = 0;
        int n = (int)heights.size();
        for (int left = 0; left < n; left++) {
            for (int right = left + 1; right < n; right++) {
                best = max(best, (right - left) * min(heights[left], heights[right]));
            }
        }
        return best;
    }
};
