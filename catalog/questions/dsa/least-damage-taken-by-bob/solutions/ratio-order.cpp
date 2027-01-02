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
        // Smaller attacks / damage first, compared by cross-multiplying, so nothing is rounded.
        sort(order.begin(), order.end(), [&](int a, int b) {
            return attacks[a] * damage[b] < attacks[b] * damage[a];
        });
        long long elapsed = 0, total = 0;
        for (int i : order) {
            elapsed += attacks[i];  // the second enemy i dies
            long long taken = damage[i] * elapsed;  // it hit Bob in every second up to then
            total += taken;
        }
        return total;
    }
};
