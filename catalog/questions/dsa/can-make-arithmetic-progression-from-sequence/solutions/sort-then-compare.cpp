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
            if (ordered[i + 1] - ordered[i] != gap) return false;
        }
        return true;
    }
};
