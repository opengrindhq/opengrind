#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestConsecutive(vector<int>& nums) {
        unordered_set<int> present(nums.begin(), nums.end());
        int best = 0;
        for (int value : present) {
            if (present.count(value - 1)) continue;
            int length = 1;
            while (present.count(value + length)) length++;
            best = max(best, length);
        }
        return best;
    }
};
