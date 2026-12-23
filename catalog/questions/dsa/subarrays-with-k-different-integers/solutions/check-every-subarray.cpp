#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int subarraysWithKDistinct(vector<int>& nums, int k) {
        int n = nums.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;
            int found = 0;  // subarrays from this start with exactly k different values
            for (int end = start; end < n; end++) {
                seen.insert(nums[end]);
                if ((int)seen.size() > k) break;  // every longer one holds these values too
                if ((int)seen.size() == k) found++;
            }
            total += found;
        }
        return total;
    }
};
