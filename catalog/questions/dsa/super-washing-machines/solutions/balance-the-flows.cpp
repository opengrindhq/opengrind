#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinMoves(vector<int>& machines) {
        long long total = 0;
        for (int count : machines) total += count;
        long long n = (long long)machines.size();
        if (total % n != 0) return -1;
        long long share = total / n;
        long long best = 0, flow = 0;
        for (int count : machines) {
            long long surplus = count - share;  // what this machine must lose; negative when it needs dresses
            // Net dresses that must cross the gap to the right of this machine; negative means leftward.
            flow += surplus;
            long long crossing = llabs(flow);
            best = max(best, max(crossing, surplus));
        }
        return (int)best;
    }
};
