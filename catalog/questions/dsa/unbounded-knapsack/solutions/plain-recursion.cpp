#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxValue(vector<int>& values, vector<int>& weights, int capacity) {
        int result = fill(values, weights, capacity);
        return result;
    }

private:
    // The most value that fits in `room`. Putting nothing in is allowed, and worth 0.
    int fill(const vector<int>& values, const vector<int>& weights, int room) {
        int most = 0;
        for (size_t i = 0; i < values.size(); i++) {
            if (weights[i] <= room) {
                int left = room - weights[i];
                int rest = fill(values, weights, left);  // the most the room left can hold
                int total = rest + values[i];
                most = max(most, total);
            }
        }
        return most;
    }
};
