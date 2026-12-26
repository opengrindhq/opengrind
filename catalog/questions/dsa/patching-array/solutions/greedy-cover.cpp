#include <vector>
using namespace std;

class Solution {
public:
    int minPatches(vector<int>& nums, int n) {
        // Every value below `missing` can already be made. It can pass 2^31, so use 64 bits.
        long long missing = 1;
        size_t i = 0;
        int patches = 0;
        while (missing <= n) {
            if (i < nums.size() && nums[i] <= missing) {
                int x = nums[i];
                missing += x;
                i++;
            } else {
                missing += missing;
                patches++;
            }
        }
        return patches;
    }
};
