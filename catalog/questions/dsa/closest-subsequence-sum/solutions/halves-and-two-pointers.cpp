#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minAbsDifference(vector<int>& nums, int goal) {
        int half = nums.size() / 2;
        vector<long long> left = subsetSums(nums, 0, half);
        vector<long long> right = subsetSums(nums, half, nums.size());
        sort(left.begin(), left.end());
        sort(right.begin(), right.end());
        long long best = goal < 0 ? -(long long)goal : goal;
        int i = 0, j = (int)right.size() - 1;
        while (i < (int)left.size() && j >= 0) {
            long long fromLeft = left[i], fromRight = right[j];
            long long total = fromLeft + fromRight;
            long long gap = total - goal;
            if (gap < 0) gap = -gap;
            best = min(best, gap);
            if (total < goal) {
                i++;
            } else if (total > goal) {
                j--;
            } else {
                break;
            }
        }
        return (int)best;
    }

private:
    // Every subset sum of nums[from..to).
    vector<long long> subsetSums(const vector<int>& nums, int from, int to) {
        vector<long long> sums = {0};
        for (int i = from; i < to; i++) {
            int size = sums.size();
            for (int j = 0; j < size; j++) sums.push_back(sums[j] + nums[i]);
        }
        return sums;
    }
};
