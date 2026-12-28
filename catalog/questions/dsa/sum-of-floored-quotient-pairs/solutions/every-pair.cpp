#include <vector>
using namespace std;

class Solution {
public:
    int sumOfFlooredPairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int a : nums) {
            for (int b : nums) {
                int quotient = a / b;
                total += quotient;
            }
        }
        return (int)(total % MOD);
    }
};
