using namespace std;

class Solution {
public:
    int countOrders(int n) {
        const long long MOD = 1000000007LL;
        long long ways = 1;
        for (long long i = 1; i <= n; i++) {
            // The new pickup and delivery take two of the 2i positions, with the pickup first: i * (2i - 1) ways.
            ways = ways * i % MOD * (2 * i - 1) % MOD;
        }
        return (int)ways;
    }
};
