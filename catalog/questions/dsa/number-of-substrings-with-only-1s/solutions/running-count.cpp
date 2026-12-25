#include <string>
using namespace std;

class Solution {
public:
    int numSub(const string& s) {
        const long long MOD = 1000000007LL;
        long long run = 0, total = 0;
        for (char ch : s) {
            run = (ch == '1') ? run + 1 : 0;
            total += run;
        }
        return (int)(total % MOD);
    }
};
