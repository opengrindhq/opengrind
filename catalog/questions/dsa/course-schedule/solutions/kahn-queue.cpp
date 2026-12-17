#include <vector>
using namespace std;

class Solution {
public:
    bool canFinish(int numCourses, vector<vector<int>>& prerequisites) {
        vector<int> waiting(numCourses, 0);  // how many unfinished courses each one still needs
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
            int taken = ready.back();
            ready.pop_back();
            done++;
            vector<int> freed;
            for (int later : unlocks[taken]) {
                waiting[later]--;
                if (waiting[later] == 0) {
                    freed.push_back(later);
                }
            }
            ready.insert(ready.end(), freed.begin(), freed.end());
        }
        return done == numCourses;
    }
};
