#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int knapsackMaxValue(vector<int>& values, vector<int>& weights, int capacity) {
        // best[room] is the most value that fits in `room` weight, using the items seen so far.
        vector<int> best(capacity + 1, 0);
        for (size_t i = 0; i < values.size(); i++) {
            // Going down keeps each item to a single use.
            for (int room = capacity; room >= weights[i]; room--) {
                best[room] = max(best[room], best[room - weights[i]] + values[i]);
            }
        }
        return best[capacity];
    }
};
