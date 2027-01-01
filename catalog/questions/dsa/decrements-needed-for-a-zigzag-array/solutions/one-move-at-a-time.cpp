#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int movesToMakeZigzag(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MAX;
        for (int lowStart = 0; lowStart <= 1; lowStart++) {
            // Each pattern starts from a fresh copy, since the moves below change it.
            vector<int> heights = nums;
            int total = 0;
            for (int i = lowStart; i < n; i += 2) {
                int smaller = INT_MAX;
                if (i > 0) smaller = min(smaller, heights[i - 1]);
                if (i + 1 < n) smaller = min(smaller, heights[i + 1]);
                while (smaller != INT_MAX && heights[i] >= smaller) {
                    heights[i]--;
                    total++;
                }
            }
            best = min(best, total);
        }
        return best;
    }
};
