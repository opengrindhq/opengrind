#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxGoodWakeups(int hours, int low, int high, vector<int>& sleeps) {
        vector<int> best(hours, -1);
        best[0] = 0;
        for (int a : sleeps) {
            vector<int> next(hours, -1);
            for (int w = 0; w < hours; w++) {
                if (best[w] < 0) continue;
                int options[2] = {a, a - 1};
                for (int s : options) {
                    int nw = (w + s) % hours;
                    int gain = (nw >= low && nw <= high) ? 1 : 0;
                    next[nw] = max(next[nw], best[w] + gain);
                }
            }
            best = next;
        }
        return *max_element(best.begin(), best.end());
    }
};
