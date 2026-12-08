#include <vector>
using namespace std;

class Solution {
public:
    bool canFinish(int numCourses, vector<vector<int>>& prerequisites) {
        vector<int> waiting(numCourses, 0);
        vector<vector<int>> unlocks(numCourses);
        for (auto& pair : prerequisites) {
            waiting[pair[0]]++;
            unlocks[pair[1]].push_back(pair[0]);
        }
        vector<int> ready;
        for (int c = 0; c < numCourses; c++) {
            if (waiting[c] == 0) {
                ready.push_back(c);
            }
        }
        int done = 0;
        while (!ready.empty()) {
            int c = ready.back();
            ready.pop_back();
            done++;
            for (int next : unlocks[c]) {
                if (--waiting[next] == 0) {
                    ready.push_back(next);
                }
            }
        }
        return done == numCourses;
    }
};
