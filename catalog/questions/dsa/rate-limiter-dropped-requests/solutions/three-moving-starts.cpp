#include <vector>
using namespace std;

class Solution {
public:
    int countDropped(vector<int>& timestamps) {
        int widths[3] = {1, 10, 60};
        int limits[3] = {3, 20, 60};
        int lows[3] = {0, 0, 0};
        int dropped = 0;
        int n = timestamps.size();
        for (int i = 0; i < n; i++) {
            int t = timestamps[i];
            bool over = false;
            for (int k = 0; k < 3; k++) {
                while (timestamps[lows[k]] <= t - widths[k]) lows[k]++;
                if (i - lows[k] + 1 > limits[k]) over = true;
            }
            if (over) dropped++;
        }
        return dropped;
    }
};
