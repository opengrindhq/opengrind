#include <vector>
using namespace std;

class Solution {
public:
    bool isCovered(vector<vector<int>>& ranges, int left, int right) {
        for (int value = left; value <= right; value++) {
            bool covered = false;
            for (auto& range : ranges) {
                int start = range[0], end = range[1];
                if (start <= value && value <= end) {
                    covered = true;
                    break;
                }
            }
            if (!covered) {
                return false;
            }
        }
        return true;
    }
};
