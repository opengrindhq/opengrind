#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> hamiltonianRoute(vector<int>& xs, vector<int>& ys, vector<vector<int>>& adjacent) {
        int n = xs.size();
        // The head sits at both ends. Only the buildings between them change order.
        vector<int> cycle(n + 1, 0);
        iota(cycle.begin(), cycle.end() - 1, 0);
        do {
            int driven = 0;
            while (driven < n && adjacent[cycle[driven]][cycle[driven + 1]] == 1) driven++;
            if (driven == n) {
                vector<vector<int>> route;
                for (int i : cycle) route.push_back({xs[i], ys[i]});
                return route;
            }
        } while (next_permutation(cycle.begin() + 1, cycle.end() - 1));
        return vector<vector<int>>{vector<int>{-1}};
    }
};
