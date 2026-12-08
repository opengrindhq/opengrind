#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findTheDistanceValue(vector<int>& arr1, vector<int>& arr2, int d) {
        vector<int> ordered = arr2;
        sort(ordered.begin(), ordered.end());
        int count = 0;
        for (int x : arr1) {
            auto it = lower_bound(ordered.begin(), ordered.end(), x);
            bool clear = true;
            // The two entries around the insertion point are the only candidates for being close.
            if (it != ordered.end() && *it - x <= d) clear = false;
            if (it != ordered.begin() && x - *(it - 1) <= d) clear = false;
            if (clear) count++;
        }
        return count;
    }
};
