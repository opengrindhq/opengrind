#include <vector>
using namespace std;

class Solution {
public:
    int knapsackMaxValue(vector<int>& values, vector<int>& weights, int capacity) {
        // Try every subset of items, and keep the most value among the subsets that fit.
        int n = (int)values.size();
        int best = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            // Bit i of mask says whether item i is taken.
            vector<int> taken;
            int total_weight = 0;
            int total_value = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    taken.push_back(values[i]);
                    total_weight += weights[i];
                    total_value += values[i];
                }
            }
            if (total_weight <= capacity && total_value > best) {
                best = total_value;
            }
        }
        return best;
    }
};
