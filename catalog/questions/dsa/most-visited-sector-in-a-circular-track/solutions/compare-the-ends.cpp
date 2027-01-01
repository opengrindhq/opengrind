#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostVisited(int n, vector<int>& rounds) {
        int start = rounds.front(), end = rounds.back();
        vector<int> result;
        for (int sector = 1; sector <= n; sector++) {
            // When start is above end, the last lap passes sector n and continues from sector 1.
            bool busiest = start <= end ? (sector >= start && sector <= end)
                                        : (sector >= start || sector <= end);
            if (busiest) result.push_back(sector);
        }
        return result;
    }
};
