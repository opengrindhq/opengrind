#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int cost(int x, int parity) {
        int k = 0;
        while (x % 2 != parity) {
            x /= 2;
            k++;
        }
        return k;
    }

    int minHalvingOperations(vector<int>& nums) {
        int startEven = 0, startOdd = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            startEven += cost(nums[i], i % 2);
            startOdd += cost(nums[i], (i + 1) % 2);
        }
        return min(startEven, startOdd);
    }
};
