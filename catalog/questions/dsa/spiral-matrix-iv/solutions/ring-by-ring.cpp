#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> spiralMatrix(int m, int n, ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        vector<vector<int>> grid(m, vector<int>(n, -1));
        int top = 0, bottom = m - 1, left = 0, right = n - 1;
        size_t k = 0;
        while (top <= bottom && left <= right && k < values.size()) {
            // One ring, clockwise from its top-left corner. Corners appear once.
            vector<pair<int, int>> ring;
            for (int c = left; c <= right; c++) ring.push_back({top, c});
            for (int r = top + 1; r <= bottom; r++) ring.push_back({r, right});
            if (top < bottom) {
                for (int c = right - 1; c >= left; c--) ring.push_back({bottom, c});
            }
            if (left < right) {
                for (int r = bottom - 1; r > top; r--) ring.push_back({r, left});
            }
            for (const auto& cell : ring) {
                if (k == values.size()) break;
                grid[cell.first][cell.second] = values[k++];
            }
            top++;
            bottom--;
            left++;
            right--;
        }
        return grid;
    }
};
