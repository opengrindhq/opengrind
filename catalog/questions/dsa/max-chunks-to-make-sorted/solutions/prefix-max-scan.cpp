#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChunksToSorted(vector<int>& arr) {
        int chunks = 0, highest = -1;
        for (int i = 0; i < (int)arr.size(); i++) {
            highest = max(highest, arr[i]);
            if (highest == i) {
                chunks++;
            }
        }
        return chunks;
    }
};
