#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k) {
        int total = 0;
        for (int a : nums) {
            if (a == k) total++;
        }
        int best = total;
        set<int> values(nums.begin(), nums.end());  // the values worth turning into k
        values.erase(k);
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            vector<int> counts(101, 0);
            int startBest = 0;  // the most copies of k any block from this start leaves
            for (int end = start; end < n; end++) {
                counts[nums[end]]++;
                for (int v : values) {
                    startBest = max(startBest, total - counts[k] + counts[v]);
                }
            }
            best = max(best, startBest);
        }
        return best;
    }
};
