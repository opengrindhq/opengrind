#include <vector>
using namespace std;

class Solution {
public:
    vector<int> instantScores(vector<vector<int>>& sheets) {
        int m = sheets.size();
        int n = sheets[0].size();
        vector<vector<int>> counts(n, vector<int>(5, 0)), last(n, vector<int>(5, -1));
        vector<int> best(n, 0), result(m, 0);
        for (int p = 0; p < m; p++) {
            vector<int>& row = sheets[p];
            for (int q = 0; q < n; q++) {
                int a = row[q];
                if (a == 0) continue;
                counts[q][a]++;
                last[q][a] = p;
                int top = 0;
                for (int o = 1; o <= 4; o++) {
                    if (counts[q][o] == 0) continue;
                    if (top == 0 || counts[q][o] > counts[q][top] || (counts[q][o] == counts[q][top] && last[q][o] > last[q][top])) top = o;
                }
                best[q] = top;
            }
            int score = 0;
            for (int q = 0; q < n; q++)
                if (row[q] != 0 && row[q] == best[q]) score++;
            result[p] = score;
        }
        return result;
    }
};
