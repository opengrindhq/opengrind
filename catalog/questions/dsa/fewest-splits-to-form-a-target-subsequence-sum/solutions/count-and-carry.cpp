#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int target) {
        long long total = 0;
        for (int v : nums) total += v;
        if (total < target) return -1;
        long long t = target;
        vector<long long> count(65, 0);
        for (int v : nums) count[__builtin_ctz(v)]++;
        int ops = 0;
        for (int bit = 0; bit < 63; bit++) {
            if ((t >> bit) & 1) {
                if (count[bit] == 0) {
                    int higher = bit + 1;
                    while (higher < 64 && count[higher] == 0) higher++;
                    if (higher == 64) return -1;
                    ops += higher - bit;
                    count[higher]--;
                    for (int k = bit + 1; k < higher; k++) count[k]++;
                    count[bit] += 2;
                }
                count[bit]--;
            }
            count[bit + 1] += count[bit] / 2;
        }
        return ops;
    }
};
