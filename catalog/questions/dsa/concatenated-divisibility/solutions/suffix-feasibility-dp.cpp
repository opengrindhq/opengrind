#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> concatenatedDivisibility(vector<int>& nums, int k) {
        int n = nums.size();
        int full = (1 << n) - 1;
        vector<int> pw(n);
        for (int i = 0; i < n; i++) {
            int p = 1 % k;
            int digits = to_string(nums[i]).size();
            for (int t = 0; t < digits; t++) p = p * 10 % k;
            pw[i] = p;
        }
        vector<vector<char>> good(full + 1, vector<char>(k, 0));
        good[full][0] = 1;
        for (int mask = full - 1; mask >= 0; mask--)
            for (int rem = 0; rem < k; rem++)
                for (int j = 0; j < n; j++)
                    if (!(mask >> j & 1) && good[mask | 1 << j][(rem * pw[j] + nums[j]) % k]) {
                        good[mask][rem] = 1;
                        break;
                    }
        if (!good[0][0]) return {};
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] < nums[b]; });
        vector<int> out;
        int mask = 0, rem = 0;
        while (mask != full) {
            for (int j : order) {
                if (mask >> j & 1) continue;
                int after = mask | 1 << j;
                int nr = (rem * pw[j] + nums[j]) % k;
                if (good[after][nr]) {
                    out.push_back(nums[j]);
                    mask = after;
                    rem = nr;
                    break;
                }
            }
        }
        return out;
    }
};
