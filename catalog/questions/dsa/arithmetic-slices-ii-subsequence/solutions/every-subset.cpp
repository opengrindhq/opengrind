#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArithmeticSlices(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        // Try every set of at least three positions, and keep the ones whose values are in equal steps.
        for (int size = 3; size <= n; size++) {
            vector<int> picked(size);
            for (int k = 0; k < size; k++) {
                picked[k] = k;
            }
            do {
                if (equalSteps(nums, picked)) {
                    count++;
                }
            } while (nextSet(picked, n));
        }
        return count;
    }

private:
    bool equalSteps(const vector<int>& nums, const vector<int>& picked) {
        long long first = (long long)nums[picked[1]] - nums[picked[0]];
        for (size_t k = 1; k + 1 < picked.size(); k++) {
            long long step = (long long)nums[picked[k + 1]] - nums[picked[k]];
            if (step != first) {
                return false;
            }
        }
        return true;
    }

    // Move to the next set of positions of the same size, or return false after the last one.
    bool nextSet(vector<int>& picked, int n) {
        int size = picked.size();
        int k = size - 1;
        while (k >= 0 && picked[k] == n - size + k) {
            k--;
        }
        if (k < 0) {
            return false;
        }
        picked[k]++;
        for (int later = k + 1; later < size; later++) {
            picked[later] = picked[later - 1] + 1;
        }
        return true;
    }
};
