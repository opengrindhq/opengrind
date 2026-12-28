#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minRescueMoves(int height, int width, int towerRow, int towerCol, int startRow, int startCol, vector<int>& peopleRow, vector<int>& peopleCol) {
        int total = 0;
        int bestExtra = INT_MAX;
        for (size_t i = 0; i < peopleRow.size(); i++) {
            int r = peopleRow[i], c = peopleCol[i];
            int toTower = abs(r - towerRow) + abs(c - towerCol);
            int fromStart = abs(r - startRow) + abs(c - startCol);
            int roundTrip = 2 * toTower;
            total += roundTrip;
            // What it costs to fetch this person first: the walk out begins at the start cell.
            int extra = fromStart - toTower;
            bestExtra = min(bestExtra, extra);
        }
        return total + bestExtra;
    }
};
