#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChunksToSorted(vector<int>& arr) {
        int chunks = 0, highest = -1;
        for (int i = 0; i < (int)arr.size(); i++) {
            int value = arr[i];
            highest = max(highest, value);
            // The first i + 1 values are exactly 0 to i when their largest value is i.
            if (highest == i) {
                chunks++;
            }
        }
        return chunks;
    }
};
