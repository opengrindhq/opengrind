#include <vector>
using namespace std;

class Solution {
    static const int MOD = 1000000007;
    const vector<int> primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};

    // The primes of v, one bit for each. 0 when a prime divides v twice.
    int primeMask(int v) {
        int mask = 0;
        for (int i = 0; i < (int)primes.size(); i++) {
            if (v % primes[i] == 0) {
                v /= primes[i];
                if (v % primes[i] == 0) return 0;
                mask |= 1 << i;
            }
        }
        return mask;
    }

public:
    int countGoodSubsets(vector<int>& nums) {
        vector<int> counts(31, 0);
        for (int v : nums) counts[v]++;
        int ones = counts[1];

        // ways[used]: how many subsets so far use exactly the primes in used.
        vector<long long> ways(1 << primes.size(), 0);
        ways[0] = 1;
        for (int v = 2; v <= 30; v++) {
            int copies = counts[v];
            if (copies == 0) continue;
            int m = primeMask(v);
            bool squareFree = m > 0;
            if (!squareFree) continue;
            for (int used = 0; used < (int)ways.size(); used++) {
                long long count = ways[used];
                if ((used & m) != 0 || count == 0) continue;
                int joined = used | m;
                long long added = count * copies;
                ways[joined] = (ways[joined] + added) % MOD;
            }
        }

        long long total = 0;
        for (int used = 1; used < (int)ways.size(); used++) total = (total + ways[used]) % MOD;
        long long answer = total;
        for (int i = 0; i < ones; i++) answer = answer * 2 % MOD;
        return (int)answer;
    }
};
