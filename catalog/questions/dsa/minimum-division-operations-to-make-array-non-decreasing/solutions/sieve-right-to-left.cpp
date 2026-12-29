#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        // spf[v] is the smallest prime factor of v; primes and 1 map to themselves.
        vector<int> spf(top + 1);
        for (int v = 0; v <= top; v++) spf[v] = v;
        int root = 1;
        while ((root + 1) * (root + 1) <= top) root++;
        // Largest p first, so the smallest factor is written last and stays.
        for (int p = root; p >= 2; p--) {
            int square = p * p;
            for (int j = square; j <= top; j += p) spf[j] = p;
        }
        int ops = 0, limit = top;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            int x = nums[i];
            int small = spf[x];
            if (x <= limit) {
                limit = x;
            } else if (small <= limit) {
                ops++;
                limit = small;
            } else {
                return -1;
            }
        }
        return ops;
    }
};
