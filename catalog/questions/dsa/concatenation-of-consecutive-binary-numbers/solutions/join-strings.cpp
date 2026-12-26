using namespace std;

class Solution {
public:
    int concatenatedBinary(int n) {
        const long long MOD = 1000000007LL;
        string joined;
        for (int i = 1; i <= n; i++) {
            string piece;
            for (int t = i; t > 0; t >>= 1) piece += char('0' + (t & 1));
            reverse(piece.begin(), piece.end());
            joined += piece;
        }
        // The whole value doesn't fit a long long, so read the string digit by digit and keep only the remainder.
        long long value = 0;
        for (char digit : joined) {
            value = (value * 2 + (digit - '0')) % MOD;
        }
        return (int)value;
    }
};
