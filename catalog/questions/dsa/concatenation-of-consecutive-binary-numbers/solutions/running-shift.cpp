using namespace std;

class Solution {
public:
    int concatenatedBinary(int n) {
        const long long MOD = 1000000007LL;
        long long result = 0;
        for (int i = 1; i <= n; i++) {
            int width = 0;
            for (int t = i; t > 0; t >>= 1) width++;
            result = ((result << width) | i) % MOD;
        }
        return (int)result;
    }
};
