#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gardenNoAdj(int n, vector<vector<int>>& paths) {
        vector<vector<int>> neighbours(n + 1);
        for (auto& p : paths) {
            neighbours[p[0]].push_back(p[1]);
            neighbours[p[1]].push_back(p[0]);
        }
        vector<int> answer(n + 1, 0);
        for (int garden = 1; garden <= n; garden++) {
            bool taken[5] = {};
            for (int h : neighbours[garden]) {
                if (answer[h]) taken[answer[h]] = true;
            }
            for (int t = 1; t <= 4; t++) {
                if (!taken[t]) {
                    answer[garden] = t;
                    break;
                }
            }
        }
        return vector<int>(answer.begin() + 1, answer.end());
    }
};
