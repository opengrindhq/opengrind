#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxHeads(vector<int>& arr) {
        int heads = 0;
        for (int x : arr) heads += x;
        int best = 0;  // flipping nothing gains 0
        int gain = 0;  // the gain of the open run, which ends at this coin
        for (int x : arr) {
            int score = x == 1 ? -1 : 1;
            int extended = gain + score;
            gain = max(0, extended);  // below zero: drop the run
            best = max(best, gain);
        }
        return heads + best;
    }
};
