#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s, int k) {
        int n = s.size();
        // counts[c] is how often letter c appears in the window [left, right).
        int counts[26] = {0};
        int right = 0;
        long long total = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && *max_element(counts, counts + 26) < k) {
                counts[s[right] - 'a']++;
                right++;
            }
            if (*max_element(counts, counts + 26) >= k) {
                // The window [left, right - 1] qualifies, so every substring from left ending at or after it does too.
                total += n - right + 1;
            }
            counts[s[left] - 'a']--;
        }
        return (int)total;
    }
};
