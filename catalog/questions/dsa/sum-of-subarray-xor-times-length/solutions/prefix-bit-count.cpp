#include <vector>
using namespace std;

class Solution {
public:
    long long xorLengthSum(vector<int>& nums) {
        const int bits = 10;
        vector<vector<long long>> count(bits, vector<long long>{1, 0});
        vector<vector<long long>> indexSum(bits, vector<long long>{0, 0});
        long long total = 0;
        int prefix = 0;
        for (long long j = 1; j <= (long long)nums.size(); j++) {
            prefix ^= nums[j - 1];
            for (int b = 0; b < bits; b++) {
                int v = (prefix >> b) & 1;
                int o = 1 - v;
                total += (1LL << b) * (j * count[b][o] - indexSum[b][o]);
                count[b][v]++;
                indexSum[b][v] += j;
            }
        }
        return total;
    }
};
