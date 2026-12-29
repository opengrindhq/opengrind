#include <vector>
using namespace std;

class Solution {
public:
    int kthNode(vector<int>& values, int cycleStart, int steps) {
        int n = (int)values.size();
        int loopLength = n - cycleStart;
        int stop = steps;
        while (stop >= n) {
            stop -= loopLength; // one lap less ends on the same node
        }
        return values[stop];
    }
};
