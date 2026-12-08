#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    long long minimumCost(string s) {
        int n = s.size();
        long long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            if (s[i] != s[i + 1]) total += min(i + 1, n - i - 1);
        }
        return total;
    }
};
