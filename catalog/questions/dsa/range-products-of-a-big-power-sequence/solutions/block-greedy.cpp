#include <vector>
using namespace std;

class Solution {
    // Sum of the exponents of the first `count` entries of the big sequence.
    static long long exponentSum(long long count) {
        long long used = 0; // entries held by the numbers 0 .. x-1
        long long exps = 0; // exponent sum of those entries
        long long ones = 0; // how many bits of x are set
        long long posSum = 0; // sum of the positions of those bits
        long long x = 0; // every number below x is passed
        // Jump over the biggest block of numbers that still fits in count, then the next size down.
        for (int b = 50; b >= 0; b--) {
            long long size = 1LL << b;
            // The block is x .. x + size - 1. All its numbers have x's bits, and each of the b lower
            // bits is set in half of them.
            long long blockLen = ones * size + b * size / 2;
            if (used + blockLen <= count) {
                long long half = size / 2;
                long long lowExps = b * (b - 1) / 2; // the exponents 0 to b - 1, added up
                long long added = posSum * size + lowExps * half;
                exps += added;
                used += blockLen;
                ones += 1;
                posSum += b;
                x += size;
            }
        }
        // What is left comes from the power list of x itself, smallest power first.
        long long remaining = count - used;
        for (int bit = 0; bit <= 50 && remaining > 0; bit++) {
            if ((x >> bit) & 1) {
                exps += bit;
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
            long long start = q[0], end = q[1], mod = q[2];
            // Every entry is a power of two, so the product is 2 raised to the sum of the exponents.
            long long upToEnd = exponentSum(end + 1);
            long long beforeStart = exponentSum(start);
            long long e = upToEnd - beforeStart;
            answer.push_back((int)powMod(2, e, mod));
        }
        return answer;
    }
};
