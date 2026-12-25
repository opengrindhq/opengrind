#include <vector>
using namespace std;

class Solution {
public:
    long long minimumFuelCost(vector<vector<int>>& roads, int seats) {
        int n = roads.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& r : roads) {
            adj[r[0]].push_back(r[1]);
            adj[r[1]].push_back(r[0]);
        }
        // Breadth-first from the capital, to learn each city's parent.
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        order.push_back(0);
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order.push_back(w);
                }
            }
        }
        // Each representative walks up to the capital, adding one to the count of every road on the way.
        vector<int> carried(n, 0);
        for (int city = 1; city < n; city++) {
            int v = city;
            while (v != 0) {
                carried[v] += 1;
                v = parent[v];
            }
        }
        long long fuel = 0;
        // Road v joins city v to its parent.
        for (int v = 1; v < n; v++) {
            long long people = carried[v];
            long long cars = (people + seats - 1) / seats;  // rounded up: a car with a free seat still drives
            fuel += cars;
        }
        return fuel;
    }
};
