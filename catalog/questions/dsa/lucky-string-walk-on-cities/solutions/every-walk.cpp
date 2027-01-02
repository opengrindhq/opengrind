#include <algorithm>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minMismatches(vector<string>& codes, vector<vector<int>>& roads, string& target) {
        int n = codes.size();
        int k = target.size() / 3;
        vector<vector<int>> adj(n);
        for (auto& r : roads) {
            adj[r[0]].push_back(r[1]);
            adj[r[1]].push_back(r[0]);
        }
        int best = target.size();  // no walk can get more letters wrong than this
        auto cost = [&](int city, int start) {
            int c = 0;
            for (int i = 0; i < 3; i++)
                if (codes[city][i] != target[start + i]) c++;
            return c;
        };
        vector<int> everyCity(n);
        for (int city = 0; city < n; city++) everyCity[city] = city;
        vector<int> walk(k);   // the city at each block
        vector<int> count(k);  // the mismatches so far, after each block
        function<void(int)> extend = [&](int t) {
            if (t == k) {
                int total = count[k - 1];
                best = min(best, total);
                return;
            }
            const vector<int>& options = t > 0 ? adj[walk[t - 1]] : everyCity;
            int before = t > 0 ? count[t - 1] : 0;
            for (int city : options) {
                walk[t] = city;
                count[t] = before + cost(city, 3 * t);
                extend(t + 1);
            }
        };
        extend(0);
        return best;
    }
};
