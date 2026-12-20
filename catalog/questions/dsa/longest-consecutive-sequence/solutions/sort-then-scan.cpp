#include <algorithm>
#include <optional>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestConsecutive(vector<int>& nums) {
        set<int> distinct(nums.begin(), nums.end());
        vector<int> ordered(distinct.begin(), distinct.end()); // every value once, smallest first
        int best = 0;
        int run = 0;
        optional<int> previous;
        for (int value : ordered) {
            if (previous && value == *previous + 1) {
                run++;
            } else {
                run = 1;
            }
            best = max(best, run);
            previous = value;
        }
        return best;
    }
};
