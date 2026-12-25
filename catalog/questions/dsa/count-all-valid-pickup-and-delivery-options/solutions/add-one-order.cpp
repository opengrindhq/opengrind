using namespace std;

class Solution {
public:
    int countOrders(int n) {
        const long long MOD = 1000000007LL;
        long long ways = 1;
        for (int i = 1; i <= n; i++) {
            long long events = 2 * i;
            long long others = events - 1;
            // The new pickup and delivery take two of the places. Half of those picks have the pickup first.
            long long pairs = events * others / 2;
            ways = ways * pairs % MOD;
        }
        return (int)ways;
    }
};
