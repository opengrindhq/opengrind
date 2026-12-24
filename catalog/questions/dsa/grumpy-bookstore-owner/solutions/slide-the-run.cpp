#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSatisfied(vector<int>& customers, vector<int>& grumpy, int minutes) {
        int n = customers.size();
        // Visitors of calm minutes are happy whichever run is picked.
        int base = 0;
        for (int i = 0; i < n; i++) {
            if (grumpy[i] == 0) base += customers[i];
        }
        int gain = 0, best = 0;
        for (int i = 0; i < n; i++) {
            // The run now ends at minute i, so minute `old` drops out of it.
            int old = i - minutes;
            int enters = grumpy[i] == 1 ? customers[i] : 0;
            int leaves = old >= 0 && grumpy[old] == 1 ? customers[old] : 0;
            gain += enters - leaves;
            if (i >= minutes - 1) best = max(best, gain);
        }
        return base + best;
    }
};
