#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int numPrimeArrangements(int n) {
        const long long MOD = 1000000007LL;
        vector<int> order(n);
        iota(order.begin(), order.end(), 1);
        long long count = 0;
        do {
            bool fits = true;
            for (int position = 1; position <= n; position++) {
                int number = order[position - 1];
                if (isPrime(number) && !isPrime(position)) {  // one misplaced prime is enough
                    fits = false;
                    break;
                }
            }
            if (fits) count++;
        } while (next_permutation(order.begin(), order.end()));
        return (int)(count % MOD);
    }

private:
    bool isPrime(int x) {
        if (x < 2) return false;
        for (int d = 2; d * d <= x; d++) {
            if (x % d == 0) return false;
        }
        return true;
    }
};
