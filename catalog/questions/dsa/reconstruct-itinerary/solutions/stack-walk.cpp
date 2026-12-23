#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findItinerary(vector<vector<string>>& tickets) {
        vector<vector<string>> sorted = tickets;
        sort(sorted.rbegin(), sorted.rend());
        map<string, vector<string>> graph;
        for (const vector<string>& ticket : sorted) {
            graph[ticket[0]].push_back(ticket[1]);
        }
        vector<string> stack = {"JFK"};
        vector<string> route;
        while (!stack.empty()) {
            string top = stack.back();
            vector<string>& options = graph[top];
            if (!options.empty()) {
                stack.push_back(options.back());
                options.pop_back();
            } else {
                // No ticket left: everything after this stop is already recorded.
                route.push_back(top);
                stack.pop_back();
            }
        }
        reverse(route.begin(), route.end());
        return route;
    }
};
