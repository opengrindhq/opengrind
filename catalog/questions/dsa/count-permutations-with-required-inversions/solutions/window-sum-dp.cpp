#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPermutations(int n, vector<vector<int>>& requirements) {
        const long long MOD = 1000000007LL;
        int cap = 0;
        for (auto& r : requirements) cap = max(cap, r[1]);
        // required[e] is the inversion count the values up to position e must have, or -1 when no requirement ends there.
        vector<int> required(n, -1);
        for (auto& r : requirements) required[r[0]] = r[1];
        // One value alone has no inversions.
        if (required[0] > 0) return 0;
        vector<long long> first(cap + 1, 0);
        first[0] = 1;
        // ways[t]: how many orders of the values so far have t inversions.
        vector<long long> ways = first;
        for (int i = 1; i < n; i++) {
            vector<long long> before = ways;
            ways.assign(cap + 1, 0);
            for (int t = 0; t <= cap; t++) {
                // The value at position i adds between 0 and i inversions, so the values before it had from `low` to t.
                int low = max(0, t - i);
                long long found = 0;
                for (int earlier = low; earlier <= t; earlier++) found += before[earlier];
                // Where a requirement ends, only its own count is kept.
                if (required[i] < 0 || t == required[i]) ways[t] = found % MOD;
            }
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)total;
    }
};
