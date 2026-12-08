#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPalindromesFrom(string s, int start, int minLen) {
        int n = s.size();
        int m = 2 * n + 1;
        string t(m, '#');
        for (int k = 0; k < n; k++) t[2 * k + 1] = s[k];
        vector<int> p(m, 0);
        int c = 0, r = 0;
        for (int i = 0; i < m; i++) {
            if (i < r) p[i] = min(r - i, p[2 * c - i]);
            while (i - p[i] - 1 >= 0 && i + p[i] + 1 < m && t[i - p[i] - 1] == t[i + p[i] + 1]) p[i]++;
            if (i + p[i] > r) { c = i; r = i + p[i]; }
        }
        int l = start - 1, count = 0;
        for (int right = l + minLen - 1; right < n; right++)
            if (p[l + right + 1] >= right - l + 1) count++;
        return count;
    }
};
