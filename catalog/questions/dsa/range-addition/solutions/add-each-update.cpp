#include <vector>
using namespace std;

class Solution {
public:
    vector<int> applyRangeUpdates(int length, vector<vector<int>>& updates) {
        vector<int> arr(length, 0);
        for (auto& update : updates) {
            int start = update[0], end = update[1], inc = update[2];
            for (int i = start; i <= end; i++) {
                arr[i] += inc;
            }
        }
        return arr;
    }
};
