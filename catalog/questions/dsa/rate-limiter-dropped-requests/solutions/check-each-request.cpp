#include <vector>
using namespace std;

class Solution {
public:
    int countDropped(vector<int>& timestamps) {
        int widths[3] = {1, 10, 60};
        int limits[3] = {3, 20, 60};
        int dropped = 0;
        int n = timestamps.size();
        for (int i = 0; i < n; i++) {
            int t = timestamps[i];
            int counts[3] = {0, 0, 0};
            bool over = false;
            for (int k = 0; k < 3; k++) {
                for (int j = 0; j <= i; j++) {
                    if (timestamps[j] > t - widths[k]) counts[k]++;
                }
                if (counts[k] > limits[k]) over = true;
            }
            if (over) dropped++;
        }
        return dropped;
    }
};
