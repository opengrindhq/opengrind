#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countOccurrences(string text, string pattern) {
        string s = pattern + "#" + text;
        int n = s.size(), m = pattern.size();
        vector<int> z(n, 0);
        int left = 0, right = 0;  // the box: the match found so far that reaches furthest right
        for (int i = 1; i < n; i++) {
            int known = 0;
            if (i < right) {
                int twin = i - left;  // the same place in the front of s
                int room = right - i;   // letters left in the box
                known = min(room, z[twin]);
            }
            z[i] = known;
            while (i + z[i] < n && s[z[i]] == s[i + z[i]]) z[i]++;
            if (i + z[i] > right) { left = i; right = i + z[i]; }
        }
        int count = 0;
        for (int i = m + 1; i < n; i++) if (z[i] >= m) count++;
        return count;
    }
};
