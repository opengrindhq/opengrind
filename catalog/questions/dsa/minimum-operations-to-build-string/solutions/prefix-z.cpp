#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        int n = s.size();
        vector<int> z(n, 0);
        if (n > 0) z[0] = n;
        int l = 0, r = 0;
        for (int i = 1; i < n; i++) {
            if (i < r) z[i] = min(r - i, z[i - l]);
            while (i + z[i] < n && s[z[i]] == s[i + z[i]]) z[i]++;
            if (i + z[i] > r) { l = i; r = i + z[i]; }
        }
        vector<int> best(n + 1, 0);
        for (int len = 1; len <= n; len++) {
            best[len] = best[len - 1] + 1;
            int half = len / 2;
            if (len % 2 == 0 && z[half] >= half) best[len] = min(best[len], best[half] + 1);
        }
        return best[n];
    }
};
