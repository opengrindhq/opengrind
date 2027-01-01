#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> concatenatedDivisibility(vector<int>& nums, int k) {
        // Sorted first, next_permutation goes from the smallest order to the largest, so the first hit is the answer.
        vector<int> order = nums;
        sort(order.begin(), order.end());
        do {
            long long rem = 0;
            for (int x : order) {
                long long shift = 10;
                while (shift <= x) shift *= 10;
                rem = (rem * shift + x) % k;
            }
            if (rem == 0) return order;
        } while (next_permutation(order.begin(), order.end()));
        return {};
    }
};
