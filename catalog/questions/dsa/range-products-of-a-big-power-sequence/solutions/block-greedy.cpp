#include <vector>
using namespace std;

class Solution {
    // Sum of the exponents of the first `count` entries of the big sequence.
    static long long exponentSum(long long count) {
        long long x = 0, used = 0, exps = 0, ones = 0, posSum = 0;
        for (int b = 50; b >= 0; b--) {
            long long half = (1LL << b) >> 1;
            long long blockLen = (ones << b) + b * half;
            if (used + blockLen <= count) {
                exps += (posSum << b) + half * (b * (b - 1) / 2);
                used += blockLen;
                x |= 1LL << b;
                ones++;
                posSum += b;
            }
        }
        long long remaining = count - used;
        for (int b = 0; b <= 50 && remaining > 0; b++) {
            if ((x >> b) & 1) {
                exps += b;
                remaining--;
            }
        }
        return exps;
    }

    static long long powMod(long long base, long long e, long long mod) {
        long long result = 1 % mod, b = base % mod;
        while (e > 0) {
            if (e & 1) result = result * b % mod;
            b = b * b % mod;
            e >>= 1;
        }
        return result;
    }

public:
    vector<int> findProductsOfElements(vector<vector<long long>>& queries) {
        vector<int> answer;
        for (auto& q : queries) {
            long long e = exponentSum(q[1] + 1) - exponentSum(q[0]);
            answer.push_back((int)powMod(2, e, q[2]));
        }
        return answer;
    }
};
