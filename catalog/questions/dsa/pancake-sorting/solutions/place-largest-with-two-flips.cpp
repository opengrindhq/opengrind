#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<int> flip(vector<int> stack, int k) {
        reverse(stack.begin(), stack.begin() + k);
        return stack;
    }

public:
    vector<int> pancakeSort(vector<int>& arr) {
        vector<int> cur = arr;
        vector<int> flips;
        // Settle the largest unsettled value first; the values above it are already in their final places.
        for (int size = (int)cur.size(); size >= 2; size--) {
            int i = find(cur.begin(), cur.end(), size) - cur.begin();
            if (i == size - 1) continue;
            vector<int> lifted = cur;
            if (i > 0) {
                // Bring the value to the top of the stack.
                lifted = flip(cur, i + 1);
                flips.push_back(i + 1);
            }
            // Now it is on top, so one flip drops it into its own slot.
            cur = flip(lifted, size);
            flips.push_back(size);
        }
        return flips;
    }
};
