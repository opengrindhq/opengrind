#include <vector>
using namespace std;

class Solution {
public:
    static vector<int> split(int code, const vector<int>& nums) {
        vector<int> exponents;
        for (int a : nums) {
            exponents.push_back(code % (a + 1));
            code /= a + 1;
        }
        return exponents;
    }

    int countFactorizations(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        // A divisor of X is one exponent per prime. Read them as digits, nums[0] first, and it gets a code.
        int size = 1;
        for (int a : nums) size *= a + 1;
        vector<vector<int>> divisors;
        for (int code = 0; code < size; code++) divisors.push_back(split(code, nums));
        // count[code]: ordered sequences whose product is that divisor. The empty sequence makes 1.
        vector<long long> count(size, 0);
        count[0] = 1;
        for (int code = 1; code < size; code++) {
            const vector<int>& have = divisors[code];
            long long total = 0;
            // The first number takes something, so what is left is a smaller divisor of this one.
            for (int left = 0; left < code; left++) {
                const vector<int>& kept = divisors[left];
                bool fits = true;
                for (size_t i = 0; i < nums.size(); i++) {
                    if (kept[i] > have[i]) fits = false;
                }
                if (fits) total = (total + count[left]) % MOD;
            }
            count[code] = total;
        }
        return (int)count[size - 1];
    }
};
