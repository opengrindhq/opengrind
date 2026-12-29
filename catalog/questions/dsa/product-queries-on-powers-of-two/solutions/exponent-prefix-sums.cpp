#include <vector>
using namespace std;

class Solution {
public:
    vector<int> productQueries(int n, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
        vector<int> exponents;
        for (int i = 0; (n >> i) > 0; i++) {
            int bit = (n >> i) & 1;
            if (bit) exponents.push_back(i);
        }
        // totals[k] is the sum of the exponents of the first k powers.
        vector<int> totals(1, 0);
        for (int e : exponents) totals.push_back(totals.back() + e);
        vector<int> answers;
        for (auto& query : queries) {
            int left = query[0], right = query[1];
            int throughRight = totals[right + 1];
            int beforeLeft = totals[left];
            int exponent = throughRight - beforeLeft;
            answers.push_back((int)powerOfTwo(exponent, MOD));
        }
        return answers;
    }

private:
    // 2^exponent modulo mod, squaring the base once for each bit of the exponent.
    long long powerOfTwo(int exponent, long long mod) {
        long long result = 1, base = 2;
        while (exponent > 0) {
            if (exponent & 1) result = result * base % mod;
            base = base * base % mod;
            exponent >>= 1;
        }
        return result;
    }
};
