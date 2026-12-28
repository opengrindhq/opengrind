#include <vector>
using namespace std;

class Solution {
public:
    long long xorLengthSum(vector<int>& nums) {
        const int bits = 10;  // values go up to 1000, which needs ten bits
        // Cut 0 comes before every value and holds 0, so each bit has seen one 0, at cut 0.
        vector<vector<long long>> count(bits, vector<long long>{1, 0});
        vector<vector<long long>> indexSum(bits, vector<long long>{0, 0});
        int prefix = 0;
        long long total = 0;
        for (int j = 1; j <= (int)nums.size(); j++) {
            prefix ^= nums[j - 1];
            for (int b = 0; b < bits; b++) {
                int v = (prefix >> b) & 1;
                int o = 1 - v;
                long long starts = count[b][o];
                if (starts > 0) {
                    long long startSum = indexSum[b][o];
                    long long lengths = starts * j - startSum;
                    long long worth = 1LL << b;
                    long long added = lengths * worth;
                    total += added;
                }
                count[b][v]++;
                indexSum[b][v] += j;
            }
        }
        return total;
    }
};
