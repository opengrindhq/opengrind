#include <vector>
using namespace std;

class Solution {
public:
    bool isSelfCrossing(vector<int>& distance) {
        const vector<int>& d = distance;
        int n = d.size();
        for (int i = 3; i < n; i++) {
            // The new leg cuts across the leg two back.
            if (d[i] >= d[i - 2] && d[i - 1] <= d[i - 3]) return true;
            // The new leg lands exactly on the leg three back, closing a loop.
            if (i >= 4 && d[i - 1] == d[i - 3] && d[i] + d[i - 4] >= d[i - 2]) return true;
            // The new leg wraps around and crosses the leg five back.
            if (i >= 5 && d[i - 2] >= d[i - 4] && d[i - 1] <= d[i - 3] && d[i - 1] + d[i - 5] >= d[i - 3] && d[i] + d[i - 4] >= d[i - 2]) return true;
        }
        return false;
    }
};
