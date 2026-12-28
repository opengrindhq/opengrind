#include <vector>
using namespace std;

class Solution {
public:
    int multiplyMod(int m, int n) {
        const int MOD = 1000000007;
        int total = 0;
        for (int used = 0; used < n; used++) {
            total = (total + m) % MOD; // below 1100000007, so an int holds it
        }
        return total;
    }
};
