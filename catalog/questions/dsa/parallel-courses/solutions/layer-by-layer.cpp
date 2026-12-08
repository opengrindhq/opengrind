#include <vector>
using namespace std;

class Solution {
public:
    int minimumSemesters(int n, vector<vector<int>>& relations) {
        vector<vector<int>> graph(n + 1);
        vector<int> indegree(n + 1, 0);
        for (size_t k = 0; k < relations.size(); k++) {
            graph[relations[k][0]].push_back(relations[k][1]);
            indegree[relations[k][1]]++;
        }
        vector<int> ready;
        for (int c = 1; c <= n; c++) {
            if (indegree[c] == 0) ready.push_back(c);
        }
        int semesters = 0, taken = 0;
        while (!ready.empty()) {
            semesters++;
            vector<int> nextReady;
            for (size_t k = 0; k < ready.size(); k++) {
                int c = ready[k];
                taken++;
                for (size_t t = 0; t < graph[c].size(); t++) {
                    int d = graph[c][t];
                    indegree[d]--;
                    if (indegree[d] == 0) nextReady.push_back(d);
                }
            }
            ready = nextReady;
        }
        return taken == n ? semesters : -1;
    }
};
