#include <vector>
using namespace std;

class Solution {
    static const int MOD = 1000000007;

    int ways(int length, const vector<int>& blocks) {
        if (length == 0) {
            int built = 1;  // nothing left to fill: one whole string
            return built;
        }
        int count = 0;
        for (int block : blocks) {  // the last block
            if (length >= block) {
                int rest = length - block;
                count = (count + ways(rest, blocks)) % MOD;
            }
        }
        return count;
    }

public:
    int countGoodStrings(int low, int high, int zero, int one) {
        const vector<int> blocks = {zero, one};
        long long total = 0;
        for (int target = low; target <= high; target++) {
            total += ways(target, blocks);
        }
        int result = total % MOD;
        return result;
    }
};
