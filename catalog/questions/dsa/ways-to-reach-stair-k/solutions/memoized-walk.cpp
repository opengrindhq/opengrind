#include <map>
#include <tuple>
using namespace std;

class Solution {
    long long target;
    long long highest;  // above this stair, Alice can never come back down to k
    map<tuple<long long, int, bool>, long long> memo;

    long long ways(long long stair, int jump, bool afterDown) {
        if (stair > highest) return 0;
        auto state = make_tuple(stair, jump, afterDown);
        auto found = memo.find(state);
        if (found != memo.end()) return found->second;
        long long here = stair == target ? 1 : 0;
        long long move = 1LL << jump;
        long long landing = stair + move;
        long long byJump = ways(landing, jump + 1, false);
        long long byDown = 0;
        if (stair > 0 && !afterDown) {
            move = -1;
            byDown = ways(stair + move, jump, true);
        }
        long long total = here + byJump + byDown;
        memo[state] = total;
        return total;
    }

public:
    int waysToReachStair(int k) {
        target = k;
        highest = target + 1;
        memo.clear();
        return (int)ways(1, 0, false);
    }
};
