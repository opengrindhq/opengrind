#include <vector>
using namespace std;

class Solution {
public:
    int findCelebrity(vector<vector<int>>& graph) {
        int n = graph.size();
        int cand = 0;
        for (int i = 1; i < n; i++) {
            int knows = graph[cand][i];
            if (knows == 1) cand = i;  // the old candidate knows someone, so it is out
            // otherwise the candidate does not know i, so i is out
        }
        for (int i = 0; i < n; i++) {
            if (i == cand) continue;
            int knows = graph[cand][i];  // must be 0
            int known = graph[i][cand];  // must be 1
            if (knows == 1 || known == 0) return -1;
        }
        return cand;
    }
};
