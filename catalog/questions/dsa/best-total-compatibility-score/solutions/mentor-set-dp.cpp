#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCompatibilitySum(vector<vector<int>>& students, vector<vector<int>>& mentors) {
        int m = students.size();
        vector<vector<int>> score(m, vector<int>(m, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < m; j++) {
                for (size_t k = 0; k < students[i].size(); k++) {
                    if (students[i][k] == mentors[j][k]) {
                        score[i][j]++;
                    }
                }
            }
        }
        vector<int> best(1 << m, -1);
        best[0] = 0;
        for (int taken = 0; taken < (1 << m); taken++) {
            if (best[taken] < 0) {
                continue;
            }
            int k = 0;
            for (int bits = taken; bits; bits >>= 1) {
                k += bits & 1;
            }
            if (k == m) {
                continue;
            }
            for (int j = 0; j < m; j++) {
                if (taken & (1 << j)) {
                    continue;
                }
                int nxt = taken | (1 << j);
                int gain = score[k][j];
                int total = best[taken] + gain;
                int kept = max(best[nxt], total);
                best[nxt] = kept;
            }
        }
        return best[(1 << m) - 1];
    }
};
