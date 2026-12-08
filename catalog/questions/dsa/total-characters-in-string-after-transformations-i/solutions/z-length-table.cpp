#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthAfterTransformations(string s, int t) {
        const long long MOD = 1000000007LL;
        // ways[i]: length of the string made from one z after i steps.
        vector<long long> ways(t + 1, 1);
        for (int i = 1; i <= t; i++) {
            ways[i] = i <= 25 ? 2 : (ways[i - 26] + ways[i - 25]) % MOD;
        }
        vector<long long> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        long long total = 0;
        for (int c = 0; c < 26; c++) {
            int stepsToZ = 25 - c;
            long long length = t >= stepsToZ ? ways[t - stepsToZ] : 1;
            total = (total + counts[c] * length) % MOD;
        }
        return (int)total;
    }
};
