#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lexicographicRank(string s) {
        int n = s.size();
        vector<long long> fact(n + 1, 1);
        for (int k = 1; k <= n; k++) fact[k] = fact[k - 1] * k;
        long long rank = 0;
        for (int i = 0; i < n; i++) {
            int smaller = 0;
            for (int j = i + 1; j < n; j++) if (s[j] < s[i]) smaller++;
            rank += smaller * fact[n - 1 - i];
        }
        return (int)(rank + 1);
    }
};
