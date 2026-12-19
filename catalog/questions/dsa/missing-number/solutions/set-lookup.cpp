#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int missingNumber(vector<int>& nums) {
        unordered_set<int> seen(nums.begin(), nums.end()); // every value the list holds
        for (int v = 0; v <= (int)nums.size(); v++) { // every value from 0 to n
            if (!seen.count(v)) {
                return v;
            }
        }
        return -1; // not reached: one value from 0 to n is always missing
    }
};
