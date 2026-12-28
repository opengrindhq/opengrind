#include <vector>
using namespace std;

class Solution {
public:
    int shortestEvenOddProduct(vector<int>& nums, int k) {
        int n = nums.size();
        int best = -1;
        for (int start = 0; start < n; start++) {
            long long evens = 0;
            long long odds = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] % 2 == 0) {
                    evens++;
                } else {
                    odds++;
                }
                long long score = evens * odds;
                if (score >= k) {
                    int length = end - start + 1;
                    if (best == -1 || length < best) {
                        best = length;
                    }
                    break;
                }
            }
        }
        return best;
    }
};
