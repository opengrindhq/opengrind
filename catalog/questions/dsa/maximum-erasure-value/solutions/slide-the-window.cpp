#include <vector>
#include <unordered_set>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumUniqueSubarray(vector<int>& nums) {
        unordered_set<int> inside;
        size_t left = 0;
        int total = 0;
        int best = 0;
        for (int x : nums) {
            while (inside.count(x)) {
                inside.erase(nums[left]);
                total -= nums[left];
                left++;
            }
            inside.insert(x);
            total += x;
            best = max(best, total);
        }
        return best;
    }
};
