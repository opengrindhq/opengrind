#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        // spf[x] is the smallest prime factor of x; primes and 1 map to themselves.
        vector<int> spf(top + 1);
        for (int x = 0; x <= top; x++) spf[x] = x;
        int root = 1;
        while ((root + 1) * (root + 1) <= top) root++;
        for (int p = root; p >= 2; p--)
            for (int j = p * p; j <= top; j += p) spf[j] = p;
        int ops = 0, nxt = top;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            int x = nums[i];
            if (x <= nxt) {
                nxt = x;
            } else if (spf[x] <= nxt) {
                ops++;
                nxt = spf[x];
            } else {
                return -1;
            }
        }
        return ops;
    }
};
