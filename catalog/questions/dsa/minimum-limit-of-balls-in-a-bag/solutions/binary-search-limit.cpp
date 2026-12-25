#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSize(vector<int>& nums, int maxOperations) {
        long long low = 1, high = *max_element(nums.begin(), nums.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            long long needed = splitsNeeded(nums, mid);
            if (needed <= maxOperations) high = mid;  // mid fits, so every bigger limit does too; mid may still be the smallest
            else low = mid + 1;  // mid needs too many splits, so every smaller limit does too
        }
        return (int)low;
    }

private:
    // A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits.
    long long splitsNeeded(const vector<int>& nums, long long limit) {
        long long total = 0;
        for (int bag : nums) total += (bag - 1) / limit;
        return total;
    }
};
