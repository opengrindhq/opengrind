#include <vector>
using namespace std;

class Solution {
public:
    int sumOfPower(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        long long answer = 0;
        // Bit i of outer says whether position i is in the subsequence. inner is a group picked from inside it.
        for (long long outer = 0; outer < (1LL << n); outer++) {
            vector<long long> found;  // the groups inside outer that add up to k
            long long inner = outer;
            while (inner > 0) {
                long long total = 0;
                for (int i = 0; i < n; i++) {
                    if (inner >> i & 1) total += nums[i];
                }
                if (total == k) found.push_back(inner);
                inner = (inner - 1) & outer;  // the next group that uses only positions in outer
            }
            long long power = found.size();
            answer = (answer + power) % MOD;
        }
        return (int)answer;
    }
};
