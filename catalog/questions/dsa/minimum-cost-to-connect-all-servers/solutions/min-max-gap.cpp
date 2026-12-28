#include <vector>
using namespace std;

class Solution {
public:
    int minConnectCost(vector<int>& servers) {
        int lo = servers[0], hi = servers[0];
        for (int s : servers) {
            if (s < lo) lo = s;
            if (s > hi) hi = s;
        }
        // The gaps between neighbours fill the line from lo to hi exactly once.
        return hi - lo;
    }
};
