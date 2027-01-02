#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSubsequence(string s, int k) {
        int kept = 0;
        long long value = 0;
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            // A one kept now is worth two to the power of the characters kept after it. No weight past 2^31 can fit.
            long long weight = 1LL << min(kept, 31);
            if (s[i] == '0') {
                // A zero adds length and no value, so it is always kept.
                kept++;
            } else if (value + weight <= k) {
                value += weight;
                kept++;
            }
        }
        return kept;
    }
};
