#include <algorithm>
#include <unordered_map>
using namespace std;

class Solution {
public:
    long long maxCoinValue(long long coin) {
        memo[0] = 0;
        return best(coin);
    }

private:
    unordered_map<long long, long long> memo;

    long long best(long long v) {
        if (memo.count(v) == 0) {
            long long half = v / 2;
            long long third = v / 3;
            long long quarter = v / 4;
            long long fromHalf = best(half);
            long long fromThird = best(third);
            long long fromQuarter = best(quarter);
            long long exchanged = fromHalf + fromThird + fromQuarter;
            memo[v] = max(v, exchanged);
        }
        return memo[v];
    }
};
