#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int lengthOfLongestSubstring(string s) {
        int best = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            unordered_set<char> seen;
            int end = start;
            while (end < n && !seen.count(s[end])) {
                seen.insert(s[end]);
                end++;
            }
            best = max(best, end - start);
        }
        return best;
    }
};
