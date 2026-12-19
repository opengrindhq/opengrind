#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsDuplicate(vector<int>& nums) {
        vector<int> ordered(nums); // a sorted copy: equal values end up side by side
        sort(ordered.begin(), ordered.end());
        for (int i = 1; i < (int)ordered.size(); i++) {
            int before = ordered[i - 1];
            int value = ordered[i];
            if (value == before) {
                return true;
            }
        }
        return false;
    }
};
