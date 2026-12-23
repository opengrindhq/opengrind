#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findOrder(int numCourses, vector<vector<int>>& prerequisites) {
        vector<int> waiting(numCourses, 0);  // how many untaken courses each one still needs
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
            int course = ready.front();
            ready.pop();
            order.push_back(course);
            vector<int> freed;
            for (int later : unlocks[course])
                if (--waiting[later] == 0) freed.push_back(later);
            for (int c : freed) ready.push(c);
        }
        // A course left out waits on another one left out, so there is a loop.
        if ((int)order.size() != numCourses) return {};
        return order;
    }
};
