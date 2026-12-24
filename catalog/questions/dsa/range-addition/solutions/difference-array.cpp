#include <vector>
using namespace std;

class Solution {
public:
    vector<int> applyRangeUpdates(int length, vector<vector<int>>& updates) {
        vector<int> diff(length + 1, 0);
        for (auto& update : updates) {
            int start = update[0], end = update[1], inc = update[2];
            int past = end + 1;
            diff[start] += inc;
            diff[past] -= inc;
        }
        vector<int> out(length);
        int running = 0;
        for (int i = 0; i < length; i++) {
            running += diff[i];
            out[i] = running;
        }
        return out;
    }
};
