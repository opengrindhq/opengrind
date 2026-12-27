#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOfSemesters(int n, vector<vector<int>>& relations, int k) {
        // A set of courses is one number: course c + 1 is the bit 1 << c.
        vector<int> need(n, 0);
        for (auto& r : relations) need[r[1] - 1] |= 1 << (r[0] - 1);
        int full = (1 << n) - 1;
        int unreached = n + 1;
        vector<int> best(1 << n, unreached); // fewest semesters that finish exactly this set
        best[0] = 0;
        for (int done = 0; done < full; done++) {
            if (best[done] == unreached) continue;
            int openCourses = 0;
            for (int c = 0; c < n; c++) {
                if (!((done >> c) & 1) && (need[c] & done) == need[c]) openCourses |= 1 << c;
            }
            int take = min(k, __builtin_popcount(openCourses)); // finishing more courses never hurts, so fill the semester
            int semesters = best[done] + 1;
            for (int pick = openCourses; pick > 0; pick = (pick - 1) & openCourses) {
                if (__builtin_popcount(pick) != take) continue;
                int after = done | pick;
                best[after] = min(best[after], semesters);
            }
        }
        return best[full];
    }
};
