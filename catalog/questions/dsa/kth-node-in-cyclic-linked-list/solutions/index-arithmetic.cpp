#include <vector>
using namespace std;

class Solution {
public:
    int kthNode(vector<int>& values, int cycleStart, int steps) {
        int n = values.size();
        if (steps < n) return values[steps]; // the walk ends before it follows the link back
        int loopLength = n - cycleStart;
        int past = steps - cycleStart; // steps taken after reaching the loop
        int offset = past % loopLength; // whole laps change nothing
        int stop = cycleStart + offset;
        return values[stop];
    }
};
