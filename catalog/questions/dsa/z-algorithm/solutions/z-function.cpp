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
        int left = 0, right = 0;
        for (int i = 1; i < n; i++) {
            if (i < right) z[i] = min(right - i, z[i - left]);
            while (i + z[i] < n && s[z[i]] == s[i + z[i]]) z[i]++;
            if (i + z[i] > right) { left = i; right = i + z[i]; }
        }
        int count = 0;
        for (int i = m + 1; i < n; i++) if (z[i] >= m) count++;
        return count;
    }
};
