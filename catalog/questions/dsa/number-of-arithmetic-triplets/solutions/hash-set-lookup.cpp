#include <unordered_set>
#include <vector>

using namespace std;

class Solution {
public:
    int arithmeticTriplets(vector<int>& nums, int diff) {
        unordered_set<int> seen(nums.begin(), nums.end());
        int count = 0;
        for (int x : nums) {
            int middle = x + diff;
            int third = x + 2 * diff;
            if (seen.count(middle) && seen.count(third)) {
                count++;
            }
        }
        return count;
    }
};
