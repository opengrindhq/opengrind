#include <vector>
using namespace std;

class Solution {
public:
    int findChampion(int n, vector<vector<int>>& edges) {
        vector<bool> beaten(n, false);
        for (auto& edge : edges) {
            beaten[edge[1]] = true;
        }
        int unbeaten = -1, count = 0;
        for (int team = 0; team < n; team++) {
            if (!beaten[team]) {
                count++;
                unbeaten = team;
            }
        }
        return count == 1 ? unbeaten : -1;
    }
};
