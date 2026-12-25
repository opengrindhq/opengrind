#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAbsoluteSum(vector<int>& nums) {
        int total = 0, highest = 0, lowest = 0, gap = 0;
        for (int x : nums) {
            total += x;
            highest = max(highest, total);
            lowest = min(lowest, total);
            gap = highest - lowest;
        }
        return gap;
    }
};
