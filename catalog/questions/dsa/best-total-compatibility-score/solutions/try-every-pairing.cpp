#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int m = 0, best = -1;
    vector<vector<int>> score;
    vector<bool> free;

    void place(int k, int total) {
        if (k == m) {
            int full = total;
            best = max(best, full);
            return;
        }
        for (int j = 0; j < m; j++) {
            if (free[j]) {
                free[j] = false;
                int gain = score[k][j];
                place(k + 1, total + gain);
                free[j] = true;
            }
        }
    }

public:
    int maxCompatibilitySum(vector<vector<int>>& students, vector<vector<int>>& mentors) {
        m = students.size();
        score.assign(m, vector<int>(m, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < m; j++) {
                for (size_t q = 0; q < students[i].size(); q++) {
                    if (students[i][q] == mentors[j][q]) {
                        score[i][j]++;
                    }
                }
            }
        }
        free.assign(m, true);
        best = -1;
        place(0, 0);
        return best;
    }
};
