#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinMoves(vector<int>& machines) {
        long long total = 0;
        for (int m : machines) total += m;
        long long n = (long long)machines.size();
        if (total % n != 0) return -1;
        long long average = total / n;
        long long best = 0, flow = 0;
        for (int m : machines) {
            long long surplus = m - average;
            // Net dresses that must cross the gap to the right of this machine.
            flow += surplus;
            best = max(best, max(flow < 0 ? -flow : flow, surplus));
        }
        return (int)best;
    }
};
