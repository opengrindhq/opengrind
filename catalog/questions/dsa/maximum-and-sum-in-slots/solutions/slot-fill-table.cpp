#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAndSum(vector<int>& nums, int numSlots) {
        int states = 1;
        for (int i = 0; i < numSlots; i++) states *= 3;
        // Digit k of a state (base 3) is how many numbers slot k + 1 holds.
        vector<int> best(states, -1);
        best[0] = 0;
        for (int x : nums) {
            vector<int> next(states, -1);
            for (int state = 0; state < states; state++) {
                if (best[state] < 0) continue;
                int weight = 1;
                for (int slot = 1; slot <= numSlots; slot++) {
                    if ((state / weight) % 3 < 2) {
                        int target = state + weight;
                        next[target] = max(next[target], best[state] + (x & slot));
                    }
                    weight *= 3;
                }
            }
            best = next;
        }
        return *max_element(best.begin(), best.end());
    }
};
