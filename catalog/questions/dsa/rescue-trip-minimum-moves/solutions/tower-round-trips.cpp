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
            int toTower = abs(peopleRow[i] - towerRow) + abs(peopleCol[i] - towerCol);
            int fromStart = abs(peopleRow[i] - startRow) + abs(peopleCol[i] - startCol);
            total += 2 * toTower;
            bestExtra = min(bestExtra, fromStart - toTower);
        }
        return total + bestExtra;
    }
};
