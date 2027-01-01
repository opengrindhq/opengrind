#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPermutations(int n, vector<vector<int>>& requirements) {
        const long long MOD = 1000000007LL;
        int cap = 0;
        for (auto& r : requirements) cap = max(cap, r[1]);
        // required[e] is the inversion count the prefix ending at e must have, or -1 when no requirement ends there.
        vector<int> required(n, -1);
        for (auto& r : requirements) required[r[0]] = r[1];
        // ways[t]: how many ways the first few values can be placed so the prefix has t inversions.
        vector<long long> start(cap + 1, 0);
        start[0] = 1;
        vector<long long> ways = start;
        for (int i = 0; i < n; i++) {
            // prefix[x] adds up the first x counts.
            // The value at position i adds between 0 and i inversions.
            vector<long long> prefix(cap + 2, 0);
            for (int t = 0; t <= cap; t++) prefix[t + 1] = (prefix[t] + ways[t]) % MOD;
            vector<long long> fresh(cap + 1, 0);
            for (int t = 0; t <= cap; t++) {
                int low = max(0, t - i);
                long long whole = prefix[t + 1];
                long long cut = prefix[low];
                fresh[t] = ((whole - cut) % MOD + MOD) % MOD;
            }
            if (required[i] >= 0) {
                for (int t = 0; t <= cap; t++) {
                    if (t != required[i]) fresh[t] = 0;
                }
            }
            ways = fresh;
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)total;
    }
};
