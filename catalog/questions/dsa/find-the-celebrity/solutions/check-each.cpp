#include <vector>
using namespace std;

class Solution {
public:
    int findCelebrity(vector<vector<int>>& graph) {
        int n = graph.size();
        for (int c = 0; c < n; c++) {
            bool passes = true;
            for (int i = 0; i < n; i++) {
                if (i == c) continue;
                int knows = graph[c][i];  // a celebrity knows nobody else
                int known = graph[i][c];  // everyone else knows a celebrity
                if (knows == 1 || known == 0) {
                    passes = false;
                    break;
                }
            }
            if (passes) return c;
        }
        return -1;
    }
};
