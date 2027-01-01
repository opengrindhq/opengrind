#include <vector>
using namespace std;

class Solution {
public:
    long long incremovableSubarrayCount(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int i = 0; i < n; i++) {
            int works = 0;
            for (int j = i; j < n; j++) {
                // Remove nums[i..j], then check that every kept value is above the one before it.
                vector<int> kept(nums.begin(), nums.begin() + i);
                kept.insert(kept.end(), nums.begin() + j + 1, nums.end());
                bool rises = true;
                for (int k = 1; k < (int)kept.size(); k++) {
                    if (kept[k - 1] >= kept[k]) {
                        rises = false;
                        break;
                    }
                }
                if (rises) works++;
            }
            total += works;
        }
        return total;
    }
};
