#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSubstring(string s, int k) {
        int n = (int)s.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int counts[26] = {0};
            int longest = 0;  // the longest valid substring that begins at start
            for (int end = start; end < n; end++) {
                counts[s[end] - 'a']++;
                if (allReach(counts, k)) longest = end - start + 1;
            }
            best = max(best, longest);
        }
        return best;
    }

private:
    // A letter that is missing doesn't count against the substring.
    bool allReach(const int counts[26], int k) {
        for (int i = 0; i < 26; i++) {
            if (counts[i] > 0 && counts[i] < k) return false;
        }
        return true;
    }
};
