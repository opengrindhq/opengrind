#include <climits>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;
    static constexpr long long INF = LLONG_MAX / 4;

    // The lowest cost of splitting s from start on, and how many splits reach it.
    pair<long long, long long> cheapestFrom(int start, const string& s, const vector<string>& words,
                                            const vector<int>& costs) {
        if (start == (int)s.size()) return {0, 1};
        long long best = INF, ways = 0;
        for (size_t w = 0; w < words.size(); w++) {
            if (s.compare(start, words[w].size(), words[w]) != 0) continue;
            int end = start + (int)words[w].size();
            pair<long long, long long> found = cheapestFrom(end, s, words, costs);
            long long rest = found.first, restWays = found.second;
            if (rest == INF) continue;
            long long total = costs[w] + rest;
            if (total < best) {
                best = total;
                ways = restWays;
            } else if (total == best) {
                ways = (ways + restWays) % MOD;
            }
        }
        return {best, ways};
    }

public:
    vector<int> minCostSplit(string& s, vector<string>& words, vector<int>& costs) {
        pair<long long, long long> answer = cheapestFrom(0, s, words, costs);
        if (answer.first == INF) return {-1, 0};
        return {(int)answer.first, (int)answer.second};
    }
};
