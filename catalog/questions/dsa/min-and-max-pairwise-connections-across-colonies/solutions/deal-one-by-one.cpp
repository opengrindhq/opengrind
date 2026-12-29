#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minMaxConnections(int m, int n) {
        vector<int> even(n, 0);   // houses in each colony, for the fewest landlines
        vector<int> tower(n, 0);  // houses in each colony, for the most
        long long least = 0, most = 0;
        for (int house = 1; house <= m; house++) {
            // Fewest: go round the colonies, so this one is never fuller than another.
            int turn = (house - 1) % n;
            int low = even[turn];  // one landline to each house already there
            least += low;
            even[turn]++;
            // Most: one house in each colony first, then everyone joins the first colony.
            int pick = house <= n ? house - 1 : 0;
            int high = tower[pick];
            most += high;
            tower[pick]++;
        }
        return {least, most};
    }
};
