#include <unordered_map>
using namespace std;

class Memoizer {
    static const long long MOD = 1000000007LL;
    unordered_map<int, long long> cache;

public:
    Memoizer() {}

    long long call(int n) {
        if (cache.count(n)) return cache[n];
        if (n < 2) {
            cache[n] = n;
            return n;
        }
        // The recursion would ask for every k from n down to 0, so fill the
        // missing ones from the bottom: same keys, same count, no deep stack.
        for (int k = 0; k <= n; k++) {
            if (!cache.count(k)) {
                long long value = k < 2 ? k : (cache[k - 1] + cache[k - 2]) % MOD;
                cache[k] = value;
            }
        }
        return cache[n];
    }

    int computeCount() {
        return (int)cache.size();
    }
};
