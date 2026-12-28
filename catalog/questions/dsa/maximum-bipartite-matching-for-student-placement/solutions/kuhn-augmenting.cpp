#include <vector>
using namespace std;

class Solution {
public:
    int maxPlacements(vector<vector<int>>& mat) {
        int n = mat[0].size();
        jobHolder.assign(n, -1);
        int placed = 0;
        for (int newcomer = 0; newcomer < (int)mat.size(); newcomer++) {
            vector<bool> visited(n, false);
            bool gotJob = tryStudent(mat, newcomer, visited);
            if (gotJob) placed++;
        }
        return placed;
    }

private:
    vector<int> jobHolder;

    bool tryStudent(vector<vector<int>>& mat, int student, vector<bool>& visited) {
        for (int job = 0; job < (int)mat[student].size(); job++) {
            if (mat[student][job] == 1 && !visited[job]) {
                visited[job] = true;
                int holder = jobHolder[job];
                if (holder == -1 || tryStudent(mat, holder, visited)) {
                    jobHolder[job] = student;
                    return true;
                }
            }
        }
        return false;
    }
};
