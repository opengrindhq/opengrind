#include <string>
using namespace std;

class Solution {
public:
    long long numberOfWays(string s) {
        int n = s.size();
        long long ways = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                // The middle pick must be the other type.
                if (s[j] == s[i]) continue;
                for (int k = j + 1; k < n; k++) {
                    if (s[k] == s[i]) ways++;
                }
            }
        }
        return ways;
    }
};
