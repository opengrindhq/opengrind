#include <vector>
using namespace std;

class Solution {
public:
    int maxPlacements(vector<vector<int>>& mat) {
        int n = mat[0].size();
        jobHolder.assign(n, -1);
        int placed = 0;
        for (int student = 0; student < (int)mat.size(); student++) {
            vector<bool> visited(n, false);
            if (trySearch(mat, student, visited)) placed++;
        }
        return placed;
    }

private:
    vector<int> jobHolder;

    bool trySearch(vector<vector<int>>& mat, int student, vector<bool>& visited) {
        for (int job = 0; job < (int)mat[student].size(); job++) {
            if (mat[student][job] == 1 && !visited[job]) {
                visited[job] = true;
                if (jobHolder[job] == -1 || trySearch(mat, jobHolder[job], visited)) {
                    jobHolder[job] = student;
                    return true;
                }
            }
        }
        return false;
    }
};
