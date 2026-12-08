#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOnesMatrix(int width, int height, int n, int limit) {
        int rowsFull = height % n, rowsBase = height / n;
        int colsFull = width % n, colsBase = width / n;
        vector<pair<int, int>> classes = {
            {(rowsBase + 1) * (colsBase + 1), rowsFull * colsFull},
            {(rowsBase + 1) * colsBase, rowsFull * (n - colsFull)},
            {rowsBase * (colsBase + 1), (n - rowsFull) * colsFull},
            {rowsBase * colsBase, (n - rowsFull) * (n - colsFull)}
        };
        sort(classes.begin(), classes.end(), [](const pair<int, int> &a, const pair<int, int> &b) { return a.first > b.first; });
        int total = 0, left = limit;
        for (const auto &c : classes) {
            int take = min(c.second, left);
            total += take * c.first;
            left -= take;
        }
        return total;
    }
};
