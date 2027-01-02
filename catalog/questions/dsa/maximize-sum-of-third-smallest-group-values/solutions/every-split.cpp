#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // Third-smallest value of nums[from..end-1].
    int thirdSmallest(vector<int>& nums, int from, int end) {
        vector<int> piece(nums.begin() + from, nums.begin() + end);
        sort(piece.begin(), piece.end());
        return piece[2];
    }

    // Highest total for the first `end` values.
    long long best(vector<int>& nums, int end) {
        long long whole = thirdSmallest(nums, 0, end);  // keep them all in one piece
        long long total = whole;
        for (int cut = 3; cut <= end - 3; cut++) {
            int score = thirdSmallest(nums, cut, end);  // the last piece, after the cut
            long long before = best(nums, cut);
            long long offer = before + score;
            total = max(total, offer);
        }
        return total;
    }

public:
    long long maxThirdSum(vector<int>& nums) {
        int n = nums.size();
        if (n < 3) return -1;
        return best(nums, n);
    }
};
