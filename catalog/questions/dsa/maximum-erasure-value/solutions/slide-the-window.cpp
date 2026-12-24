#include <vector>
#include <unordered_set>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumUniqueSubarray(vector<int>& nums) {
        unordered_set<int> inside;
        int left = 0;
        int total = 0;
        int best = 0;
        int n = nums.size();
        for (int right = 0; right < n; right++) {
            int x = nums[right];
            // Drop values from the front until the old copy of x is gone.
            while (inside.count(x)) {
                int gone = nums[left];
                inside.erase(gone);
                total -= gone;
                left++;
            }
            inside.insert(x);
            total += x;
            best = max(best, total);
        }
        return best;
    }
};
