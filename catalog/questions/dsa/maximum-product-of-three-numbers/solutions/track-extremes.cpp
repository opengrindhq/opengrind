#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumProduct(vector<int>& nums) {
        int top[3] = {INT_MIN, INT_MIN, INT_MIN}; // the three largest values, biggest first
        int low[2] = {INT_MAX, INT_MAX};          // the two smallest values, smallest first
        for (int x : nums) {
            if (x > top[0]) { top[2] = top[1]; top[1] = top[0]; top[0] = x; }
            else if (x > top[1]) { top[2] = top[1]; top[1] = x; }
            else if (x > top[2]) { top[2] = x; }
            if (x < low[0]) { low[1] = low[0]; low[0] = x; }
            else if (x < low[1]) { low[1] = x; }
        }
        int right = top[0] * top[1] * top[2];
        int both = low[0] * low[1] * top[0];
        return max(right, both);
    }
};
