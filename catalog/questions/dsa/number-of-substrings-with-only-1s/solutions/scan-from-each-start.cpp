#include <string>
using namespace std;

class Solution {
public:
    int numSub(const string& s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            long long found = 0;
            int end = start;
            while (end < n && s[end] == '1') {
                found++;
                end++;
            }
            total += found;
        }
        return (int)(total % MOD);
    }
};
