#include <vector>
using namespace std;

class Solution {
public:
    long long countHouses(int n) {
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;  // no cards: one way, build nothing
        int widest = (n + 1) / 3;  // the widest row that n cards can pay for
        for (int t = 1; t <= widest; t++) {
            int cost = 3 * t - 1;
            // Going down from n means each row size is used at most once.
            for (int total = n; total >= cost; total--) {
                int rest = total - cost;
                long long skip = ways[total];  // houses without this row
                long long take = ways[rest];   // houses that get this row underneath
                ways[total] = skip + take;
            }
        }
        return ways[n];
    }
};
