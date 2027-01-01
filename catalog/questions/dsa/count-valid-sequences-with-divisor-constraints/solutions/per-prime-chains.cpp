#include <vector>
using namespace std;

class Solution {
public:
    int countNiceSequences(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        int n = arr.size();
        vector<bool> isPrime(n + 1, true);
        vector<int> primes;
        for (int i = 2; i <= n; i++) {
            if (!isPrime[i]) continue;
            primes.push_back(i);
            for (long long j = (long long)i * i; j <= n; j += i) isPrime[j] = false;
        }

        // known[position] is the value a power of a prime must hold, or -1 while it is free.
        vector<int> known(n + 1, -1);
        for (int m = 1; m <= n; m++) {
            int entry = arr[m - 1];
            if (entry == -1) continue;
            if (entry < 0 || entry >= m) return 0;
            for (int factor : primes) {
                if (factor > m) break;
                long long power = factor;
                while (m % power == 0) {
                    int position = (int)power;
                    int before = known[position];
                    int needed = entry % position;
                    if (before != -1 && before != needed) return 0;
                    known[position] = needed;
                    power *= factor;
                }
            }
        }

        long long result = 1;
        for (int p : primes) {
            vector<int> ways(1, 1);
            int previous = 1;
            long long power = p;
            while (power <= n) {
                int position = (int)power;
                vector<int> row(position, 0);
                for (int value = 0; value < position; value++) {
                    if (known[position] == -1 || known[position] == value) row[value] = ways[value % previous];
                }
                ways = row;
                previous = position;
                power *= p;
            }
            long long choices = 0;
            for (int way : ways) choices += way;
            result = result * choices % MOD;
        }
        return (int)result;
    }
};
