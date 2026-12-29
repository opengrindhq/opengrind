#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAndSum(vector<int>& nums, int numSlots) {
        int states = 1;
        for (int i = 0; i < numSlots; i++) states *= 3;
        // A state is a base-3 number: digit k is how many numbers slot k + 1 holds (0, 1 or 2).
        // best[state] is the highest score that fills the slots this way, or -1 if nothing does yet.
        vector<int> best(states, -1);
        best[0] = 0;
        for (int x : nums) {
            vector<int> next(states, -1);  // a fresh table, so x is placed exactly once
            for (int state = 0; state < states; state++) {
                if (best[state] < 0) continue;
                int weight = 1;
                for (int slot = 1; slot <= numSlots; slot++) {
                    if ((state / weight) % 3 < 2) {  // this slot has a free place
                        int target = state + weight;
                        int gain = x & slot;
                        int total = best[state] + gain;
                        next[target] = max(next[target], total);
                    }
                    weight *= 3;
                }
            }
            best = next;
        }
        return *max_element(best.begin(), best.end());
    }
};
