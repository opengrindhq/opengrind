#include <algorithm>
#include <deque>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int longestBalanced(vector<vector<int>>& nums) {
        map<pair<int, int>, deque<int>> starts;
        map<int, int> last;
        starts[{0, 0}].push_back(0);
        int counts[3] = {0, 0, 0};
        int low = 0, best = 0;
        for (int r = 0; r < (int)nums.size(); r++) {
            int cat = nums[r][0], val = nums[r][1];
            auto seen = last.find(val);
            if (seen != last.end()) low = max(low, seen->second + 1);
            last[val] = r;
            counts[cat]++;
            deque<int>& q = starts[{counts[1] - counts[0], counts[2] - counts[0]}];
            while (!q.empty() && q.front() < low) q.pop_front();
            if (!q.empty()) best = max(best, r + 1 - q.front());
            q.push_back(r + 1);
        }
        return best;
    }
};
