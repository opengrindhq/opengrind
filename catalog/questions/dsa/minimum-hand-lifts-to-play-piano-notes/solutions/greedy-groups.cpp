#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minLifts(vector<int>& notes, int k) {
        int groups = 1;
        int low = notes[0], high = notes[0];
        for (size_t i = 1; i < notes.size(); i++) {
            low = min(low, notes[i]);
            high = max(high, notes[i]);
            if (high - low > k) {
                groups++;
                low = high = notes[i];
            }
        }
        return groups - 1;
    }
};
