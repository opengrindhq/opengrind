#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestNearMatch(string s, string t) {
        int n = (int)s.size(), m = (int)t.size(), best = 0;
        auto vowel = [](char c) { return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u'; };
        for (int shift = -(m - 1); shift < n; shift++) {
            int lo = max(0, shift), hi = min(n, m + shift);
            int left = lo, soft = -1;
            for (int i = lo; i < hi; i++) {
                char x = s[i], y = t[i - shift];
                if (x != y) {
                    if (vowel(x) != vowel(y)) {
                        left = i + 1;
                        soft = -1;
                        continue;
                    }
                    if (soft >= left) left = soft + 1;
                    soft = i;
                }
                best = max(best, i + 1 - left);
            }
        }
        return best;
    }
};
