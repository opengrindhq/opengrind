#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int repeatedNTimes(vector<int>& nums) {
        unordered_set<int> seen; // every value passed so far
        for (int i = 0; i < (int)nums.size(); i++) {
            int x = nums[i];
            if (seen.count(x)) return x;
            seen.insert(x);
        }
        return -1;
    }
};
