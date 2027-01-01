#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSum(vector<int>& nums, int m, int k) {
        unordered_map<int, int> counts;  // each value in the window -> how many copies are inside
        long long total = 0, best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int joining = nums[i];
            counts[joining]++;
            total += joining;
            if (i >= k) {
                int old = i - k;  // the position that leaves
                int leaving = nums[old];
                total -= leaving;
                counts[leaving]--;
                if (counts[leaving] == 0) counts.erase(leaving);  // the last copy left
            }
            if (i >= k - 1) {
                int distinct = counts.size();
                if (distinct >= m) best = max(best, total);
            }
        }
        return best;
    }
};
