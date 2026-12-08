#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSize(vector<int>& nums, int maxOperations) {
        long long low = 1, high = *max_element(nums.begin(), nums.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            if (splitsNeeded(nums, mid) <= maxOperations) high = mid;
            else low = mid + 1;
        }
        return (int)low;
    }

private:
    // A bag of size a split into pieces of at most limit needs (a - 1) / limit splits.
    long long splitsNeeded(const vector<int>& nums, long long limit) {
        long long total = 0;
        for (int bag : nums) total += (bag - 1) / limit;
        return total;
    }
};
