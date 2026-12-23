#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minWindowSubsequence(string s1, string s2) {
        int n = s1.size(), m = s2.size();
        // latest[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
        vector<int> latest(m + 1, -1);
        int shortest = -1, begin = -1;
        for (int i = 0; i < n; i++) {
            latest[0] = i;
            // Go backwards so latest[j - 1] still holds the value from before this letter.
            for (int j = m; j >= 1; j--) {
                if (s1[i] != s2[j - 1] || latest[j - 1] < 0) continue;
                if (j == m) {
                    int start = latest[m - 1], length = i - start + 1;
                    if (shortest < 0 || length < shortest || (length == shortest && start < begin)) {
                        shortest = length;
                        begin = start;
                    }
                }
                latest[j] = max(latest[j], latest[j - 1]);
            }
        }
        return shortest < 0 ? "" : s1.substr(begin, shortest);
    }
};
