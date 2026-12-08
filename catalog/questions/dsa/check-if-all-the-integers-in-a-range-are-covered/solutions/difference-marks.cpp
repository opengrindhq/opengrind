#include <vector>
using namespace std;

class Solution {
public:
    bool isCovered(vector<vector<int>>& ranges, int left, int right) {
        vector<int> marks(52, 0);
        for (auto& range : ranges) {
            marks[range[0]]++;
            marks[range[1] + 1]--;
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
