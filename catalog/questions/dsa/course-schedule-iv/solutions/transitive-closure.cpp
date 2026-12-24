#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> checkIfPrerequisite(int numCourses, vector<vector<int>>& prerequisites, vector<vector<int>>& queries) {
        vector<vector<bool>> reach(numCourses, vector<bool>(numCourses, false));
        for (const vector<int>& pair : prerequisites) {
            reach[pair[0]][pair[1]] = true;
        }
        // Let each course take a turn as the middle stop: every course before it now reaches every course after it.
        for (int mid = 0; mid < numCourses; mid++) {
            vector<int> before, after;
            for (int course = 0; course < numCourses; course++) {
                if (reach[course][mid]) before.push_back(course);
                if (reach[mid][course]) after.push_back(course);
            }
            for (int start : before) {
                for (int end : after) {
                    reach[start][end] = true;
                }
            }
        }
        vector<bool> answers;
        for (const vector<int>& query : queries) {
            answers.push_back(reach[query[0]][query[1]]);
        }
        return answers;
    }
};
