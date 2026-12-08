#include <vector>
using namespace std;

class Solution {
public:
    int findCelebrity(vector<vector<int>>& graph) {
        int n = graph.size();
        int cand = 0;
        for (int i = 1; i < n; i++) {
            if (graph[cand][i] == 1) cand = i;
        }
        for (int i = 0; i < n; i++) {
            if (i != cand && (graph[cand][i] == 1 || graph[i][cand] == 0)) return -1;
        }
        return cand;
    }
};
