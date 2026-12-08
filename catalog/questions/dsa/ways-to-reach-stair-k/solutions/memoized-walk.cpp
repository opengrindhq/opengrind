#include <map>
#include <tuple>
using namespace std;

class Solution {
    long long target;
    map<tuple<long long, int, bool>, long long> memo;

    long long ways(long long stair, int jump, bool afterDown) {
        if (stair > target + 1) return 0;  // from above target + 1, no step down chain can come back
        auto key = make_tuple(stair, jump, afterDown);
        auto found = memo.find(key);
        if (found != memo.end()) return found->second;
        long long total = stair == target ? 1 : 0;
        total += ways(stair + (1LL << jump), jump + 1, false);
        if (stair > 0 && !afterDown) total += ways(stair - 1, jump, true);
        memo[key] = total;
        return total;
    }

public:
    int waysToReachStair(int k) {
        target = k;
        memo.clear();
        return (int)ways(1, 0, false);
    }
};
