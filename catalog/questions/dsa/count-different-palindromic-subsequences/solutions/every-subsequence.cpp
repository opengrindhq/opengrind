#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countPalindromicSubsequences(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        // A set keeps each palindrome once, however many ways it can be made.
        unordered_set<string> found;
        // Each bit of mask says whether that letter of s is kept. Mask 0 keeps nothing, so start at 1.
        // The mask fits while n is below 63. A longer string would never finish anyway.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            string kept;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) kept += s[i];
            }
            string backwards(kept.rbegin(), kept.rend());
            if (kept == backwards) found.insert(kept);
        }
        return (int)(found.size() % MOD);
    }
};
