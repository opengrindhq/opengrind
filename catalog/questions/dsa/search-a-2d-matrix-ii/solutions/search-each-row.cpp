#include <vector>
using namespace std;

class Solution {
public:
    bool searchMatrix(vector<vector<int>>& matrix, int target) {
        for (auto& row : matrix) {
            int lo = 0, hi = (int)row.size() - 1;
            while (lo <= hi) {
                int mid = lo + (hi - lo) / 2;
                int value = row[mid];
                if (value == target) return true;
                if (value < target) lo = mid + 1;
                else hi = mid - 1;
            }
        }
        return false;
    }
};
