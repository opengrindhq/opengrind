#include <vector>
using namespace std;

// Multiply exp copies of base, one at a time, keeping only the remainder by mod.
static long long powMod(long long base, long long exp, long long mod) {
    long long result = 1 % mod;
    for (long long used = 0; used < exp; used++) {
        long long product = result * base;
        result = product % mod;
    }
    return result;
}

class Solution {
public:
    vector<int> goodIndices(vector<vector<int>>& variables, int target) {
        vector<int> answer;
        for (int i = 0; i < (int)variables.size(); i++) {
            int a = variables[i][0], b = variables[i][1];
            int c = variables[i][2], m = variables[i][3];
            long long digit = powMod(a, b, 10);
            long long value = powMod(digit, c, m);
            if (value == target) {
                answer.push_back(i);
            }
        }
        return answer;
    }
};
