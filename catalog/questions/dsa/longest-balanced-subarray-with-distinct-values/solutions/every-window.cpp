#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestBalanced(vector<vector<int>>& nums) {
        int n = nums.size(), best = 0;
        for (int start = 0; start < n; start++) {
            int counts[3] = {0, 0, 0};
            unordered_set<int> seen;
            int longest = 0;
            int stop = start;
            while (stop < n && !seen.count(nums[stop][1])) {
                int cat = nums[stop][0], val = nums[stop][1];
                seen.insert(val);
                counts[cat]++;
                stop++;
                if (counts[0] == counts[1] && counts[1] == counts[2]) longest = stop - start;
            }
            best = max(best, longest);
        }
        return best;
    }
};
