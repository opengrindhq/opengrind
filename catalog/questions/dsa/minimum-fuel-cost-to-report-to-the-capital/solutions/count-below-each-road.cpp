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
        // Breadth-first order from the capital: every city comes after its parent.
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
        vector<long long> below(n, 1);
        long long fuel = 0;
        // Children are handled before their parents, so each count is complete when it is used.
        for (int i = n - 1; i >= 1; i--) {
            int v = order[i];
            long long people = below[v];
            long long cars = (people + seats - 1) / seats;  // rounded up: a car with a free seat still drives
            fuel += cars;
            int p = parent[v];
            below[p] += people;
        }
        return fuel;
    }
};
