#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minStartValue(vector<int>& nums) {
        int total = 0;
        int lowest = 0;
        for (int value : nums) {
            total += value;
            lowest = min(lowest, total);
        }
        return 1 - lowest;
    }
};
