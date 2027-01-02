#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestRoute(int cities, vector<vector<int>>& routes, int start, int goal) {
        vector<vector<bool>> hasRoute(cities, vector<bool>(cities, false));
        for (auto& r : routes) hasRoute[r[0]][r[1]] = true;
        int best = 0;
        // Every order of cities to put before the goal. The list grows as we read it.
        vector<vector<int>> orders = {{start}};
        for (size_t i = 0; i < orders.size(); i++) {
            vector<int> order = orders[i];
            vector<int> plan = order;
            plan.push_back(goal);
            int last = (int)plan.size() - 1;
            int reached = 0;  // the position in the plan that its routes get us to
            while (reached < last && hasRoute[plan[reached]][plan[reached + 1]]) reached++;
            int count = reached == last ? (int)plan.size() : 0;
            best = max(best, count);
            for (int city = 0; city < cities; city++) {
                if (city != goal && find(order.begin(), order.end(), city) == order.end()) {
                    vector<int> longer = order;
                    longer.push_back(city);
                    orders.push_back(longer);
                }
            }
        }
        return best;
    }
};
