#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isKPalindrome(string s, int k) {
        int n = s.size();
        vector<int> nextRow(n, 0);
        for (int i = n - 1; i >= 0; i--) {
            vector<int> cur(n, 0);
            cur[i] = 1;
            for (int j = i + 1; j < n; j++) {
                if (s[i] == s[j]) {
                    cur[j] = nextRow[j - 1] + 2;
                } else {
                    cur[j] = max(nextRow[j], cur[j - 1]);
                }
            }
            nextRow = cur;
        }
        return n - nextRow[n - 1] <= k;
    }
};
