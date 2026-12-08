#include <algorithm>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minRemoval(vector<int>& nums) {
        int n = nums.size();
        unordered_map<int, int> last;
        for (int i = 0; i < n; i++) last[nums[i]] = i;
        int start = n;
        unordered_set<int> seen;
        while (start > 0 && !seen.count(nums[start - 1])) {
            start--;
            seen.insert(nums[start]);
        }
        int best = start;
        int required = 0;
        seen.clear();
        for (int p = 1; p <= n; p++) {
            int v = nums[p - 1];
            if (seen.count(v)) break;
            seen.insert(v);
            required = max(required, last[v] + 1);
            int j = max(start, max(required, p));
            best = min(best, j - p);
        }
        return best;
    }
};
