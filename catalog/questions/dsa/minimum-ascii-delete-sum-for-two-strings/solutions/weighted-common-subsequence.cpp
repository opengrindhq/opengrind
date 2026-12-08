#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeleteSum(string s1, string s2) {
        int m = s1.size(), n = s2.size();
        // prev[j]: the most valuable common subsequence of the first i-1 letters of s1 and the first j letters of s2
        vector<int> prev(n + 1, 0), cur(n + 1, 0);
        int total = 0;
        for (char c : s1) total += c;
        for (char c : s2) total += c;
        for (int i = 1; i <= m; i++) {
            cur[0] = 0;
            for (int j = 1; j <= n; j++) {
                if (s1[i - 1] == s2[j - 1]) {
                    cur[j] = prev[j - 1] + s1[i - 1];
                } else {
                    cur[j] = max(prev[j], cur[j - 1]);
                }
            }
            swap(prev, cur);
        }
        return total - 2 * prev[n];
    }
};
