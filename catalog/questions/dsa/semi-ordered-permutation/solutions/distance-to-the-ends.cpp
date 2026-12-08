#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int semiOrderedPermutation(vector<int>& nums) {
        int n = nums.size();
        int oneAt = find(nums.begin(), nums.end(), 1) - nums.begin();
        int lastAt = find(nums.begin(), nums.end(), n) - nums.begin();
        int moves = oneAt + (n - 1 - lastAt);
        if (oneAt > lastAt) moves--;
        return moves;
    }
};
