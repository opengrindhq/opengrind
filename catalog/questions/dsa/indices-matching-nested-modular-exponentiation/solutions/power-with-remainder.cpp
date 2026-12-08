#include <vector>
using namespace std;

// Base to the power exp, with the remainder after dividing by mod, by repeated squaring.
static long long powMod(long long base, long long exp, long long mod) {
    long long result = 1 % mod;
    base %= mod;
    while (exp > 0) {
        if (exp & 1) {
            result = result * base % mod;
        }
        base = base * base % mod;
        exp >>= 1;
    }
    return result;
}

class Solution {
public:
    vector<int> goodIndices(vector<vector<int>>& variables, int target) {
        vector<int> answer;
        for (int i = 0; i < (int)variables.size(); i++) {
            long long a = variables[i][0], b = variables[i][1];
            long long c = variables[i][2], m = variables[i][3];
            // The first power only matters modulo 10, so take the remainder straight away.
            long long digit = powMod(a, b, 10);
            if (powMod(digit, c, m) == target) {
                answer.push_back(i);
            }
        }
        return answer;
    }
};
