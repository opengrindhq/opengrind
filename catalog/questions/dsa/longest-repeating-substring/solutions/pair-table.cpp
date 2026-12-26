#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestRepeatingSubstring(string s) {
        int n = s.size();
        int best = 0;
        vector<int> nextRow(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            vector<int> cur(n + 1, 0);
            for (int j = i + 1; j < n; j++) {
                // How far the starts one letter later match.
                int before = nextRow[j + 1];
                if (s[i] == s[j]) {
                    cur[j] = before + 1;
                    best = max(best, cur[j]);
                }
            }
            nextRow = cur;
        }
        return best;
    }
};
