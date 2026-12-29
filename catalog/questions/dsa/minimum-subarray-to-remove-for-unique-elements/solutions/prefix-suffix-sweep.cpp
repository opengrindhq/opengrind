#include <algorithm>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minRemoval(vector<int>& nums) {
        int n = nums.size();
        unordered_map<int, int> last;  // value -> the last position it appears at
        for (int i = 0; i < n; i++) last[nums[i]] = i;
        int start = n;
        unordered_set<int> seen;
        while (start > 0 && !seen.count(nums[start - 1])) {
            start--;
            seen.insert(nums[start]);
        }
        // nums[start..] is the longest back with no repeat. Cutting everything before it works.
        int best = start;
        int j = start;  // the back that stays starts at j
        int required = 0;
        seen.clear();
        for (int p = 1; p <= n; p++) {
            int v = nums[p - 1];  // the front that stays is the first p values
            if (seen.count(v)) break;
            seen.insert(v);
            int lastCopy = last[v];
            required = max(required, lastCopy + 1);  // the back must start past every copy of a front value
            j = max(start, max(required, p));
            int removed = j - p;
            best = min(best, removed);
        }
        return best;
    }
};
