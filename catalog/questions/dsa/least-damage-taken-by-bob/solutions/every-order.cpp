#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long leastDamage(int power, vector<int>& damage, vector<int>& health) {
        int n = damage.size();
        vector<long long> attacks(n);
        for (int i = 0; i < n; i++) {
            attacks[i] = (health[i] + power - 1) / power;  // rounded up
        }
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        long long best = -1;
        do {
            vector<long long> dies(n);  // the second each enemy dies
            long long elapsed = 0, total = 0;
            for (int i : order) {
                elapsed += attacks[i];
                dies[i] = elapsed;
                total += damage[i] * dies[i];
            }
            if (best == -1 || total < best) best = total;
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
