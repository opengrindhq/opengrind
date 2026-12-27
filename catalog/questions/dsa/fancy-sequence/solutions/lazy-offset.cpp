#include <vector>
using namespace std;

class Fancy {
    static const long long MOD = 1000000007LL;
    // A value reads as stored * mul + add, so changing the pair changes every value at once.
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
        long long offset = ((val - add) % MOD + MOD) % MOD;  // undo the add first, then the multiply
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
        long long raw = stored[idx] * mul + add;
        return (int)(raw % MOD);
    }
};
