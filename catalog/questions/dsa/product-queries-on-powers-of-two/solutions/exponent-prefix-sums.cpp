#include <vector>
using namespace std;

class Solution {
public:
    vector<int> productQueries(int n, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
        vector<long long> totals(1, 0);
        for (int i = 0; (n >> i) > 0; i++) {
            if ((n >> i) & 1) totals.push_back(totals.back() + i);
        }
        vector<int> answers;
        for (auto& query : queries) {
            long long exponent = totals[query[1] + 1] - totals[query[0]];
            long long result = 1, base = 2;
            while (exponent > 0) {
                if (exponent & 1) result = result * base % MOD;
                base = base * base % MOD;
                exponent >>= 1;
            }
            answers.push_back((int)result);
        }
        return answers;
    }
};
