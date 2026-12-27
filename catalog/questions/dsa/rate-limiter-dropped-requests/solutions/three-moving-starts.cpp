#include <vector>
using namespace std;

class Solution {
public:
    int countDropped(vector<int>& timestamps) {
        int widths[3] = {1, 10, 60};
        int limits[3] = {3, 20, 60};
        int lows[3] = {0, 0, 0};  // where each window starts in the list
        int counts[3] = {0, 0, 0};
        int dropped = 0;
        int n = timestamps.size();
        for (int i = 0; i < n; i++) {
            int t = timestamps[i];
            bool over = false;
            for (int k = 0; k < 3; k++) {
                // A time too old for this request is too old for every later one.
                while (timestamps[lows[k]] <= t - widths[k]) lows[k]++;
                counts[k] = i - lows[k] + 1;
                if (counts[k] > limits[k]) over = true;
            }
            if (over) dropped++;
        }
        return dropped;
    }
};
