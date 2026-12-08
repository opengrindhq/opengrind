#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPalindromes(string s, int k) {
        int n = s.size();
        // pal[a][b] is true when s[a..b] reads the same forwards and backwards.
        vector<vector<bool>> pal(n, vector<bool>(n, false));
        for (int a = n - 1; a >= 0; a--)
            for (int b = a; b < n; b++)
                if (s[a] == s[b] && (b - a < 2 || pal[a + 1][b - 1]))
                    pal[a][b] = true;

        int count = 0, last = -1;
        for (int end = 0; end < n; end++)
            for (int start = last + 1; start <= end - k + 1; start++)
                if (pal[start][end]) {
                    count++;
                    last = end;
                    break;
                }
        return count;
    }
};
