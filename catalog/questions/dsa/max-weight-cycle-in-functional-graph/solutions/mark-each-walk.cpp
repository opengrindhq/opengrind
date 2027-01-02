#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCycleWeight(vector<int>& target, vector<int>& weight) {
        int n = target.size();
        vector<int> owner(n, -1), position(n, 0), path;
        long long best = LLONG_MIN;
        for (int start = 0; start < n; start++) {
            if (owner[start] != -1) continue;
            path.clear();
            int node = start;
            while (owner[node] == -1) {
                owner[node] = start;
                position[node] = (int)path.size();
                path.push_back(node);
                node = target[node];
            }
            if (owner[node] == start) {
                size_t first = position[node];
                long long total = 0;
                for (size_t i = first; i < path.size(); i++) total += weight[path[i]];
                best = max(best, total);
            }
        }
        return (int)best;
    }
};
