#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minIncrementForUnique(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        long long moves = 0;
        long long last = -1;
        for (int x : values) {
            // Take the lowest spot that is at least x and above the spot the previous value took.
            long long slot = max((long long)x, last + 1);
            long long distance = slot - x;
            moves += distance;
            last = slot;
        }
        return (int)moves;
    }
};
