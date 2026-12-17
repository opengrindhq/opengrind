#include <vector>
using namespace std;

class Solution {
public:
    bool canFinish(int numCourses, vector<vector<int>>& prerequisites) {
        vector<vector<int>> unlocks(numCourses);
        for (auto& pair : prerequisites) {
            unlocks[pair[1]].push_back(pair[0]);
        }
        for (int start = 0; start < numCourses; start++) {
            vector<bool> seen(numCourses, false);
            vector<int> stack = unlocks[start];
            while (!stack.empty()) {
                int course = stack.back();
                stack.pop_back();
                if (course == start) {
                    return false;  // the search came back round to where it began
                }
                if (!seen[course]) {
                    seen[course] = true;
                    for (int later : unlocks[course]) {
                        stack.push_back(later);
                    }
                }
            }
        }
        return true;
    }
};
