#include <algorithm>
#include <deque>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestBalanced(vector<vector<int>>& nums) {
        unordered_map<long long, deque<int>> starts;
        unordered_map<int, int> last;
        starts[0].push_back(0);
        int counts[3] = {0, 0, 0};
        int low = 0, best = 0;
        for (int r = 0; r < (int)nums.size(); r++) {
            int cat = nums[r][0], val = nums[r][1];
            auto seen = last.find(val);
            if (seen != last.end()) {
                int earlier = seen->second;
                low = max(low, earlier + 1);
            }
            last[val] = r;
            counts[cat]++;
            int end = r + 1;
            // The two gaps packed into one number. Each is at most 100,000 either way, so no two keys collide.
            long long gaps = (counts[1] - counts[0]) * 1000000LL + (counts[2] - counts[0]);
            deque<int>& same = starts[gaps];
            while (!same.empty() && same.front() < low) same.pop_front();
            int length = 0;
            if (!same.empty()) {
                int start = same.front();
                length = end - start;
                best = max(best, length);
            }
            same.push_back(end);
        }
        return best;
    }
};
