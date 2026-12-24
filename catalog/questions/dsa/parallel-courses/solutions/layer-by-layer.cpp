#include <vector>
using namespace std;

class Solution {
public:
    int minimumSemesters(int n, vector<vector<int>>& relations) {
        vector<vector<int>> unlocks(n + 1);
        vector<int> waiting(n + 1, 0);  // how many prerequisites of each course are not taken yet
        for (auto& r : relations) {
            unlocks[r[0]].push_back(r[1]);
            waiting[r[1]]++;
        }
        vector<int> ready;
        for (int c = 1; c <= n; c++) {
            if (waiting[c] == 0) ready.push_back(c);
        }
        int semesters = 0, taken = 0;
        while (!ready.empty()) {
            semesters++;
            vector<int> took = ready;  // this semester takes everything that was ready when it began
            ready.clear();             // what opens now has to wait for the next semester
            for (int c : took) {
                taken++;
                for (int later : unlocks[c]) {
                    waiting[later]--;
                    if (waiting[later] == 0) ready.push_back(later);
                }
            }
        }
        // A course never taken waits on another one never taken, so there is a loop.
        return taken == n ? semesters : -1;
    }
};
