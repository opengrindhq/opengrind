#include <vector>
using namespace std;

class Solution {
    bool isFree(int c, vector<vector<int>>& prerequisites, vector<bool>& taken) {
        for (auto& p : prerequisites)
            if (p[0] == c && !taken[p[1]]) return false;
        return true;
    }

public:
    vector<int> findOrder(int numCourses, vector<vector<int>>& prerequisites) {
        vector<bool> taken(numCourses, false);
        vector<int> order;
        while ((int)order.size() < numCourses) {
            vector<int> took;     // what this pass takes
            vector<int> skipped;  // what this pass tries and has to leave for the next one
            for (int c = 0; c < numCourses; c++) {
                if (taken[c]) continue;
                if (isFree(c, prerequisites, taken)) {
                    taken[c] = true;
                    order.push_back(c);
                    took.push_back(c);
                } else {
                    skipped.push_back(c);
                }
            }
            if (took.empty()) return {};  // a whole pass took nothing, so no later pass can either
        }
        return order;
    }
};
