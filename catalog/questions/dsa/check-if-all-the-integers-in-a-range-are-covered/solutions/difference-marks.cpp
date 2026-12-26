#include <vector>
using namespace std;

class Solution {
public:
    bool isCovered(vector<vector<int>>& ranges, int left, int right) {
        vector<int> marks(52, 0);
        for (auto& range : ranges) {
            int start = range[0], end = range[1];
            marks[start]++;
            int after = end + 1;
            marks[after]--;
        }
        int running = 0;
        for (int value = 1; value <= right; value++) {
            running += marks[value];
            if (value >= left && running <= 0) {
                return false;
            }
        }
        return true;
    }
};
