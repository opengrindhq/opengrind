#include <vector>
using namespace std;

class Solution {
public:
    int minimumSemesters(int n, vector<vector<int>>& relations) {
        vector<bool> done(n + 1, false);
        int finished = 0, semesters = 0;
        while (finished < n) {
            vector<int> took;     // what this semester takes
            vector<int> skipped;  // what it checks and has to leave for a later semester
            for (int c = 1; c <= n; c++) {
                if (done[c]) continue;
                bool blocked = false;
                for (auto& r : relations) {
                    if (r[1] == c && !done[r[0]]) {
                        blocked = true;
                        break;
                    }
                }
                if (blocked) skipped.push_back(c);
                else took.push_back(c);
            }
            if (took.empty()) return -1;  // nothing changed, so no later semester can take anything either
            for (int c : took) done[c] = true;  // only now, so no course follows a prerequisite within one semester
            finished += (int)took.size();
            semesters++;
        }
        return semesters;
    }
};
