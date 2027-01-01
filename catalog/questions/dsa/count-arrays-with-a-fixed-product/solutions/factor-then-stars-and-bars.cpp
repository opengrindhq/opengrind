#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

long long power(long long base, long long exp) {
    long long result = 1;
    base %= MOD;
    while (exp > 0) {
        if (exp & 1) result = result * base % MOD;
        base = base * base % MOD;
        exp >>= 1;
    }
    return result;
}

// C(spots, e) modulo MOD, for a small e.
long long choose(long long spots, long long e) {
    long long num = 1, den = 1;
    for (long long i = 1; i <= e; i++) {
        num = num * ((spots - e + i) % MOD) % MOD;
        den = den * i % MOD;
    }
    return num * power(den, MOD - 2) % MOD;
}

class Solution {
public:
    vector<int> waysToFillArray(vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& query : queries) {
            long long n = query[0];
            long long rest = query[1];
            long long ways = 1;
            for (long long p = 2; p * p <= rest; p++) {
                long long e = 0;
                while (rest % p == 0) {
                    rest /= p;
                    e++;
                }
                long long shares = 1;
                if (e > 0) {
                    // A line of e copies and n - 1 dividers: choose which spots hold the copies.
                    long long spots = n + e - 1;
                    shares = choose(spots, e);
                }
                ways = ways * shares % MOD;
            }
            // What is left is one prime to the first power: n ways to pick its slot.
            if (rest > 1) ways = ways * n % MOD;
            answers.push_back((int)ways);
        }
        return answers;
    }
};
