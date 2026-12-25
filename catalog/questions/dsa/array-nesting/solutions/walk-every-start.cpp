#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int arrayNesting(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;
            int x = start;
            while (!seen.count(x)) {
                seen.insert(x);
                x = nums[x];
            }
            best = max(best, (int)seen.size());
        }
        return best;
    }
};
