#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int shipWithinDays(vector<int>& weights, int days) {
        // The heaviest package ships whole, so no smaller capacity can work.
        int heaviest = *max_element(weights.begin(), weights.end());
        for (int capacity = heaviest;; capacity++) {
            // Load greedily: a package starts a new day only when it would push the open day over the capacity.
            vector<vector<int>> loads(1);
            int load = 0;
            for (int w : weights) {
                int grown = load + w;
                if (grown > capacity) {
                    loads.push_back({w});
                    load = w;
                } else {
                    loads.back().push_back(w);
                    load = grown;
                }
            }
            int needed = loads.size();
            if (needed <= days) {
                return capacity;
            }
        }
    }
};
