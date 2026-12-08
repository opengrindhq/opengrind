#include <algorithm>
#include <unordered_map>
using namespace std;

class Solution {
public:
    long long maxCoinValue(long long coin) {
        unordered_map<long long, long long> memo;
        memo[0] = 0;
        return best(coin, memo);
    }

private:
    long long best(long long v, unordered_map<long long, long long>& memo) {
        auto it = memo.find(v);
        if (it != memo.end()) return it->second;
        long long result = max(v, best(v / 2, memo) + best(v / 3, memo) + best(v / 4, memo));
        memo[v] = result;
        return result;
    }
};
