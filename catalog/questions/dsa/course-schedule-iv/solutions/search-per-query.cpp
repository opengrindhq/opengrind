#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> checkIfPrerequisite(int numCourses, vector<vector<int>>& prerequisites, vector<vector<int>>& queries) {
        vector<vector<int>> after(numCourses);
        for (const vector<int>& pair : prerequisites) {
            after[pair[0]].push_back(pair[1]);
        }
        vector<bool> answers;
        for (const vector<int>& query : queries) {
            int u = query[0], v = query[1];
            vector<bool> seen(numCourses, false);
            seen[u] = true;
            vector<int> stack = {u};
            bool found = false;
            while (!stack.empty() && !found) {
                int course = stack.back();
                stack.pop_back();
                for (int nxt : after[course]) {
                    if (nxt == v) {
                        found = true;
                        break;
                    }
                    if (!seen[nxt]) {
                        seen[nxt] = true;
                        stack.push_back(nxt);
                    }
                }
            }
            answers.push_back(found);
        }
        return answers;
    }
};
