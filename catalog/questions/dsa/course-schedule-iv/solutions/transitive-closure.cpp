#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> checkIfPrerequisite(int numCourses, vector<vector<int>>& prerequisites, vector<vector<int>>& queries) {
        vector<vector<bool>> reach(numCourses, vector<bool>(numCourses, false));
        for (const vector<int>& pre : prerequisites) {
            reach[pre[0]][pre[1]] = true;
        }
        for (int mid = 0; mid < numCourses; mid++) {
            for (int start = 0; start < numCourses; start++) {
                if (!reach[start][mid]) continue;
                for (int end = 0; end < numCourses; end++) {
                    if (reach[mid][end]) reach[start][end] = true;
                }
            }
        }
        vector<bool> result;
        result.reserve(queries.size());
        for (const vector<int>& query : queries) {
            result.push_back(reach[query[0]][query[1]]);
        }
        return result;
    }
};
