#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubsequence(string s, int k) {
        // best[c] is the smallest value of c kept characters taken from the end of s. Anything above k is capped.
        long long cap = (long long)k + 1;
        vector<long long> best(s.size() + 1, cap);
        best[0] = 0;
        int longest = 0;
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            // Go down in length so each step reads the length below it from before this character was added.
            for (int c = longest + 1; c > 0; c--) {
                // A one with c - 1 kept characters after it. No weight past 2^31 can fit.
                long long weight = 1LL << min(c - 1, 31);
                long long value = best[c - 1] + (s[i] == '1' ? weight : 0);
                if (value < best[c]) {
                    best[c] = value;
                    longest = max(longest, c);
                }
            }
        }
        return longest;
    }
};
