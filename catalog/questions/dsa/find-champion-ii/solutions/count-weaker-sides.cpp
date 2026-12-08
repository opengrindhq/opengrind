#include <vector>
using namespace std;

class Solution {
public:
    int findChampion(int n, vector<vector<int>>& edges) {
        vector<bool> weakerSide(n, false);
        for (auto& edge : edges) {
            weakerSide[edge[1]] = true;
        }
        int champion = -1, count = 0;
        for (int team = 0; team < n; team++) {
            if (!weakerSide[team]) {
                count++;
                champion = team;
            }
        }
        return count == 1 ? champion : -1;
    }
};
