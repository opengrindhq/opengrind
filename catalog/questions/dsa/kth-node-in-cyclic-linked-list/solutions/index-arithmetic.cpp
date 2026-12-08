#include <vector>
using namespace std;

class Solution {
public:
    int kthNode(vector<int>& values, int cycleStart, int steps) {
        int n = values.size();
        if (steps < n) return values[steps];
        return values[cycleStart + (steps - cycleStart) % (n - cycleStart)];
    }
};
