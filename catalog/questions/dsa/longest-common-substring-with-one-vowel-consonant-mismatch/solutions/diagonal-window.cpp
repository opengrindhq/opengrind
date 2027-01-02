#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestNearMatch(string s, string t) {
        int n = (int)s.size(), m = (int)t.size();
        int best = 0;
        // Each shift is one way to line the strings up: s[i] faces t[i - shift].
        for (int shift = -(m - 1); shift < n; shift++) {
            int lo = max(0, shift), hi = min(n, m + shift);
            int left = lo;  // where the window starts in s
            int soft = -1;  // where the window's one allowed mismatch is, or -1
            for (int i = lo; i < hi; i++) {
                int j = i - shift;
                char x = s[i], y = t[j];
                if (x != y) {
                    if (isVowel(x) != isVowel(y)) {
                        left = i + 1;  // no match may hold this pair
                        soft = -1;
                    } else {
                        if (soft >= left) left = soft + 1;  // drop only the older mismatch
                        soft = i;
                    }
                }
                int length = i + 1 - left;
                best = max(best, length);
            }
        }
        return best;
    }

private:
    bool isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }
};
