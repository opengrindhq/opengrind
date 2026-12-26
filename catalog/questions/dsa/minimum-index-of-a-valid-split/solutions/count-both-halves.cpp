#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumIndex(vector<int>& nums) {
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            int leftDominant = dominantOf(nums, 0, i + 1);
            int rightDominant = dominantOf(nums, i + 1, n);
            if (leftDominant != NONE && leftDominant == rightDominant) return i;
        }
        return -1;
    }

private:
    static constexpr int NONE = 0;  // every value is at least 1

    // The dominant value of places start to end - 1.
    int dominantOf(const vector<int>& nums, int start, int end) {
        unordered_map<int, int> counts;
        for (int k = start; k < end; k++) counts[nums[k]]++;
        for (const auto& [value, count] : counts) {
            if (2 * count > end - start) return value;
        }
        return NONE;
    }
};
