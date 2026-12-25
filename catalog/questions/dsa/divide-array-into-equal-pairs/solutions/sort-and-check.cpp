#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool divideArray(vector<int>& nums) {
        vector<int> ordered(nums); // a sorted copy: equal values end up side by side
        sort(ordered.begin(), ordered.end());
        for (int i = 0; i < (int)ordered.size(); i += 2) {
            int first = ordered[i];
            int second = ordered[i + 1];
            if (first != second) {
                return false; // no copy of first is left to be its partner
            }
        }
        return true;
    }
};
