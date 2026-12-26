#include <string>
using namespace std;

class Solution {
public:
    int countHomogenous(string s) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            size_t j = i;
            while (j < s.size() && s[j] == s[i]) {
                total += 1;
                j += 1;
            }
        }
        return (int)(total % MOD);
    }
};
