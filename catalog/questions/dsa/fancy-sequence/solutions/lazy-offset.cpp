#include <vector>
using namespace std;

class Fancy {
    static const long long MOD = 1000000007LL;
    // Each stored value is undone by the current pair, so one multiplier and one addend update them all.
    vector<long long> stored;
    long long mul = 1, add = 0, invMul = 1;

    static long long power(long long base, long long exp) {
        long long result = 1;
        base %= MOD;
        while (exp > 0) {
            if (exp & 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

public:
    Fancy() {}

    void append(int val) {
        long long offset = ((val - add) % MOD + MOD) % MOD;
        stored.push_back(offset * invMul % MOD);
    }

    void addAll(int inc) {
        add = (add + inc) % MOD;
    }

    void multAll(int m) {
        mul = mul * m % MOD;
        add = add * m % MOD;
        invMul = invMul * power(m, MOD - 2) % MOD;
    }

    int getIndex(int idx) {
        if (idx >= (int)stored.size()) return -1;
        return (int)((stored[idx] * mul + add) % MOD);
    }
};
