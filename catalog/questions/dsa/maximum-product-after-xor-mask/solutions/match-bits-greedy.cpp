using namespace std;

class Solution {
public:
    int maximumXorProduct(long long a, long long b, int n) {
        const long long mod = 1000000007LL;
        long long mask = 0;
        // Bits at or above n can't change, so they already set how far apart the two results start.
        long long gap = ((a >> n) << n) - ((b >> n) << n);
        for (int i = n - 1; i >= 0; i--) {
            long long bitA = (a >> i) & 1LL;
            long long bitB = (b >> i) & 1LL;
            if (bitA == bitB) {
                mask |= (1LL - bitA) << i;
            } else if (gap > 0) {
                mask |= (1LL - bitB) << i;
                gap -= 1LL << i;
            } else {
                mask |= (1LL - bitA) << i;
                gap += 1LL << i;
            }
        }
        long long first = (a ^ mask) % mod;
        long long second = (b ^ mask) % mod;
        return (int)(first * second % mod);
    }
};
