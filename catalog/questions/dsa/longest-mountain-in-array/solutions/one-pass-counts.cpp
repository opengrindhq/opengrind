#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestMountain(vector<int>& arr) {
        int best = 0, up = 0, down = 0;
        for (size_t i = 1; i < arr.size(); i++) {
            if (arr[i] > arr[i - 1]) {
                if (down > 0) {
                    // A new climb after a fall: the old mountain is over.
                    up = 0;
                    down = 0;
                }
                up++;
            } else if (arr[i] < arr[i - 1] && up > 0) {
                down++;
                best = max(best, up + down + 1);
            } else {
                // A flat step breaks every piece.
                up = 0;
                down = 0;
            }
        }
        return best;
    }
};
