#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findFinalValue(vector<int>& nums, int original) {
        unordered_set<int> present(nums.begin(), nums.end());
        while (present.count(original)) {
            original *= 2;
        }
        return original;
    }
};
