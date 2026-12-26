#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minLengthAfterRemovals(vector<int>& nums) {
        int n = nums.size();
        // The list is sorted, so copies of a number sit side by side: find the longest run.
        int most = 1, run = 1;
        for (int i = 1; i < n; i++) {
            run = nums[i] == nums[i - 1] ? run + 1 : 1;
            most = max(most, run);
        }
        // A pair takes away at most one copy of the most common number, so each copy needs one of the others.
        if (2 * most > n) return 2 * most - n;
        return n % 2;
    }
};
