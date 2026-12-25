#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    bool canMakeArithmeticProgression(vector<int>& arr) {
        vector<int> ordered = arr;
        sort(ordered.begin(), ordered.end());
        int gap = ordered[1] - ordered[0];
        for (size_t i = 0; i + 1 < ordered.size(); i++) {
            int left = ordered[i];
            int right = ordered[i + 1];
            int nextGap = right - left;
            if (nextGap != gap) return false;
        }
        return true;
    }
};
