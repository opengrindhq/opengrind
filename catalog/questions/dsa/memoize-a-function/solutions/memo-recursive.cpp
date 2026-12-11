#include <functional>
#include <map>
#include <vector>
using namespace std;

class Memoizer {
    static const long long MOD = 1000000007LL;
    // Keyed by the whole argument list, so f(1, 2) and f(2, 1) differ.
    map<vector<long long>, long long> cache;
    int count = 0;
    function<long long(const vector<long long>&)> fib;

    long long memo(const vector<long long>& args) {
        auto it = cache.find(args);
        if (it != cache.end()) return it->second;
        count++;
        long long result = fib(args);
        cache[args] = result;
        return result;
    }

public:
    Memoizer() {
        fib = [this](const vector<long long>& args) -> long long {
            long long n = args[0];
            if (n < 2) return n;
            return (memo({n - 1}) + memo({n - 2})) % MOD;
        };
    }

    long long call(int n) {
        return memo({(long long)n});
    }

    int computeCount() {
        return count;
    }
};
