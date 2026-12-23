#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxValue(vector<int>& values, vector<int>& weights, int capacity) {
        // best[room] is the most value a bag with that much room can hold.
        vector<int> best(capacity + 1, 0);
        for (int room = 1; room <= capacity; room++) {
            // Anything that fits in a smaller bag still fits in this one.
            int most = best[room - 1];
            for (size_t i = 0; i < values.size(); i++) {
                if (weights[i] <= room) {
                    int left = room - weights[i];
                    int total = best[left] + values[i];
                    most = max(most, total);
                }
            }
            best[room] = most;
        }
        return best[capacity];
    }
};
