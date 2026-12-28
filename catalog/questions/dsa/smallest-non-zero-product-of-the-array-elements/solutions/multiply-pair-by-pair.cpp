using namespace std;

class Solution {
public:
    int minNonZeroProduct(int p) {
        const long long MOD = 1000000007LL;
        long long largest = (1LL << p) - 1;
        long long product = largest % MOD;
        // Each value below 2^(p-1) pairs with the value whose digits are all opposite to its own.
        for (long long value = 1; value < (1LL << (p - 1)); value++) {
            long long partner = largest - value;
            // Fits in 64 bits for p up to 32. A larger p has too many pairs for this loop anyway.
            long long unchanged = value * partner;
            // Swaps inside the pair keep its sum, so it can become 1 and everything else.
            long long low = 1, high = value + partner - 1;
            long long lopsided = low * high;
            product = product * (min(unchanged, lopsided) % MOD) % MOD;
        }
        return (int)product;
    }
};
