#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionFactor(vector<int>& xs, vector<int>& ys) {
        int n = xs.size();
        if (n == 2) return 0;
        auto splittable = [&](int d) -> bool {
            vector<int> color(n, -1);
            for (int start = 0; start < n; start++) {
                if (color[start] != -1) continue;
                color[start] = 0;
                vector<int> stack = {start};
                while (!stack.empty()) {
                    int u = stack.back();
                    stack.pop_back();
                    // Too close to u, and not in the other group yet.
                    vector<int> close;
                    for (int v = 0; v < n; v++) {
                        if (v != u && abs(xs[u] - xs[v]) + abs(ys[u] - ys[v]) < d && color[v] != 1 - color[u]) close.push_back(v);
                    }
                    for (int v : close) {
                        if (color[v] == color[u]) return false;
                        color[v] = 1 - color[u];
                        stack.push_back(v);
                    }
                }
            }
            return true;
        };
        int lo = 0, hi = 40001;
        while (hi - lo > 1) {
            int mid = (lo + hi) / 2;
            if (splittable(mid)) lo = mid;
            else hi = mid;
        }
        int answer = lo; // lo splits, and hi = lo + 1 does not
        return answer;
    }
};
