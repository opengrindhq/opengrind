#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSelectedElements(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        // best[v] is the longest run of picked final values that ends exactly at v.
        vector<int> best(ordered.back() + 2, 0);
        for (int value : ordered) {
            int raised = value + 1;
            // All three are read before anything is written, so this element is used only once.
            int below = best[value - 1];
            int here = best[value];
            int above = best[raised];
            int keep = 1 + below;
            int bump = 1 + here;
            best[value] = max(here, keep);
            best[raised] = max(above, bump);
        }
        return *max_element(best.begin(), best.end());
    }
};
