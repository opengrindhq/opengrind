#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumBags(vector<int>& capacity, vector<int>& rocks, int additionalRocks) {
        // How many more rocks each bag needs to be full.
        int n = capacity.size();
        vector<int> gaps(n);
        vector<int> waiting(n);  // the bags not filled yet
        for (int i = 0; i < n; i++) {
            gaps[i] = capacity[i] - rocks[i];
            waiting[i] = i;
        }

        int left = additionalRocks;
        int full = 0;
        while (!waiting.empty()) {
            // Look at every waiting bag to find the cheapest one to finish.
            auto best = min_element(waiting.begin(), waiting.end(),
                                    [&](int a, int b) { return gaps[a] < gaps[b]; });
            int gap = gaps[*best];
            if (gap > left) break;
            left -= gap;
            full++;
            waiting.erase(best);
        }
        return full;
    }
};
