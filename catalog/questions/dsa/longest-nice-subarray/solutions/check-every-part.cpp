#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    bool isNice(const vector<int>& nums, int start, int end) {
        for (int a = start; a <= end; a++)
            for (int b = a + 1; b <= end; b++)
                if ((nums[a] & nums[b]) != 0) return false;
        return true;
    }

public:
    int longestNiceSubarray(vector<int>& nums) {
        int best = 0, n = nums.size();
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                bool nice = isNice(nums, start, end);
                if (nice) {
                    int length = end - start + 1;
                    best = max(best, length);
                }
            }
        }
        return best;
    }
};
