#include <string>
using namespace std;

class Solution {
public:
    int numberOfWays(string corridor) {
        const long long MOD = 1000000007LL;
        int seats = 0, plants = 0;
        long long ways = 1;
        for (char c : corridor) {
            if (c == 'P') {
                plants++;
                continue;
            }
            if (seats > 0 && seats % 2 == 0) {
                int places = plants + 1;
                ways = ways * places % MOD;
            }
            seats++;
            plants = 0;
        }
        if (seats == 0 || seats % 2 == 1) return 0;
        return (int)ways;
    }
};
