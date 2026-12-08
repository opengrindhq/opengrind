using namespace std;

class Solution {
public:
    int minNonZeroProduct(int p) {
        const long long MOD = 1000000007LL;
        long long largest = (1LL << p) - 1;
        long long pairs = (1LL << (p - 1)) - 1;
        long long base = (largest - 1) % MOD, result = 1;
        for (long long e = pairs; e > 0; e >>= 1) {
            if (e & 1) result = result * base % MOD;
            base = base * base % MOD;
        }
        return (int)(largest % MOD * result % MOD);
    }
};
