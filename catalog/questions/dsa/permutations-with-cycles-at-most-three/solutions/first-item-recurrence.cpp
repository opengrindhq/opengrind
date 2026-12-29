#include <vector>
using namespace std;

class Solution {
public:
    int countPermutations(int n) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(n + 1, 0);  // ways[k]: how many permutations of k items count
        ways[0] = 1;                       // no items: one way, do nothing
        for (int i = 1; i <= n; i++) {
            long long partners = i - 1;                   // where item i can move to
            long long orders = partners * (i - 2) % MOD;  // and then where that item can move to
            long long less1 = ways[i - 1];
            long long less2 = i >= 2 ? ways[i - 2] : 0;
            long long less3 = i >= 3 ? ways[i - 3] : 0;
            long long pairs = partners * less2 % MOD;
            long long threes = orders * less3 % MOD;
            long long total = (less1 + pairs + threes) % MOD;
            ways[i] = total;
        }
        return (int)ways[n];
    }
};
