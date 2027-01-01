#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodSubsequences(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        long long total = 0;
        // Bit i of mask says whether position i is taken.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> taken;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) taken.push_back(i);
            vector<int> uses(26, 0);
            for (int i : taken) uses[s[i] - 'a']++;
            int most = 0, least = n;
            for (int u : uses)
                if (u > 0) {
                    most = max(most, u);
                    least = min(least, u);
                }
            if (most == least) total++;
        }
        return (int)(total % MOD);
    }
};
