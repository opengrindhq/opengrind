#include <vector>
using namespace std;

class Solution {
public:
    int kthNode(vector<int>& values, int cycleStart, int steps) {
        int last = (int)values.size() - 1;
        int node = 0;
        for (int taken = 1; taken <= steps; taken++) {
            // The last node's link leads back to the start of the loop.
            node = node == last ? cycleStart : node + 1;
        }
        return values[node];
    }
};
