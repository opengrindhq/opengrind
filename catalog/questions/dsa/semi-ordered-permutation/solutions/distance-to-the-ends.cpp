#include <vector>
using namespace std;

class Solution {
public:
    int semiOrderedPermutation(vector<int>& nums) {
        int n = nums.size();
        int oneAt = 0, lastAt = 0;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) oneAt = i;
            if (nums[i] == n) lastAt = i;
        }
        int toFront = oneAt;  // the entries before the 1
        int toBack = n - 1 - lastAt;  // the entries after the largest value
        int moves = toFront + toBack;
        // The 1 passes the largest value on its way left, and that swap moves both.
        if (oneAt > lastAt) moves--;
        return moves;
    }
};
