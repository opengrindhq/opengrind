#include <algorithm>
#include <climits>
#include <cstdlib>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minRescueMoves(int height, int width, int towerRow, int towerCol, int startRow, int startCol, vector<int>& peopleRow, vector<int>& peopleCol) {
        int best = INT_MAX;
        for (size_t first = 0; first < peopleRow.size(); first++) {
            int r = peopleRow[first], c = peopleCol[first];
            // Only the first trip walks out from the start cell.
            int out = abs(r - startRow) + abs(c - startCol);
            int back = abs(r - towerRow) + abs(c - towerCol);
            int firstTrip = out + back;
            vector<int> trips;
            for (size_t i = 0; i < peopleRow.size(); i++) {
                int toTower = abs(peopleRow[i] - towerRow) + abs(peopleCol[i] - towerCol);
                trips.push_back(i == first ? firstTrip : 2 * toTower);
            }
            int walked = accumulate(trips.begin(), trips.end(), 0);
            best = min(best, walked);
        }
        return best;
    }
};
