#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findOrder(int numCourses, vector<vector<int>>& prerequisites) {
        vector<int> waiting(numCourses, 0);
        vector<vector<int>> unlocks(numCourses);
        for (auto& p : prerequisites) {
            waiting[p[0]]++;
            unlocks[p[1]].push_back(p[0]);
        }
        queue<int> ready;
        for (int c = 0; c < numCourses; c++)
            if (waiting[c] == 0) ready.push(c);
        vector<int> order;
        while (!ready.empty()) {
            int c = ready.front();
            ready.pop();
            order.push_back(c);
            for (int nxt : unlocks[c])
                if (--waiting[nxt] == 0) ready.push(nxt);
        }
        if ((int)order.size() != numCourses) return {};
        return order;
    }
};
