#include <string>
using namespace std;

class Solution {
public:
    int longestSubsequence(string s, int k) {
        int kept = 0;
        long long value = 0;
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            if (s[i] == '0') {
                // A zero adds length and no value, so it is always kept.
                kept++;
            } else if (kept < 31 && value + (1LL << kept) <= k) {
                // A one kept now is worth two to the power of the characters kept after it.
                value += 1LL << kept;
                kept++;
            }
        }
        return kept;
    }
};
