#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> zFunction(const string& text) {
        int n = text.size();
        vector<int> z(n, 0);
        int left = 0, right = 0;
        for (int i = 1; i < n; i++) {
            if (i < right) z[i] = min(right - i, z[i - left]);
            while (i + z[i] < n && text[z[i]] == text[i + z[i]]) z[i]++;
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
        }
        return z;
    }

    int minStartingIndex(string s, string pattern) {
        int n = s.size(), m = pattern.size();
        string reversedS(s.rbegin(), s.rend());
        string reversedPattern(pattern.rbegin(), pattern.rend());
        vector<int> fromLeft = zFunction(pattern + "#" + s);
        vector<int> fromRight = zFunction(reversedPattern + "#" + reversedS);
        for (int i = 0; i + m <= n; i++) {
            int matched = fromLeft[m + 1 + i];
            if (matched >= m) return i;
            int end = i + m - 1;
            if (fromRight[m + 1 + (n - 1 - end)] >= m - matched - 1) return i;
        }
        return -1;
    }
};
