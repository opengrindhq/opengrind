#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestUnreachableOr(vector<int>& nums) {
        unordered_set<int> present(nums.begin(), nums.end());
        int power = 1;
        while (present.count(power)) power *= 2;
        return power;
    }
};
