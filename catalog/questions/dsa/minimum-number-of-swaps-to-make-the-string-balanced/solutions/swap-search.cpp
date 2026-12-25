#include <queue>
#include <string>
#include <unordered_set>
#include <utility>
using namespace std;

class Solution {
public:
    int minSwaps(string s) {
        // Breadth-first search over every string that swaps can reach. The first balanced one found is the fewest swaps.
        unordered_set<string> seen = {s};
        std::queue<pair<string, int>> queue;
        queue.push({s, 0});
        while (!queue.empty()) {
            auto [t, swaps] = queue.front();
            queue.pop();
            if (balanced(t)) return swaps;
            int n = t.size();
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    if (t[i] != t[j]) {
                        string u = t;
                        swap(u[i], u[j]);
                        if (seen.insert(u).second) queue.push({u, swaps + 1});
                    }
                }
            }
        }
        return -1;
    }

private:
    bool balanced(const string& t) {
        int depth = 0;
        for (char c : t) {
            depth += c == '[' ? 1 : -1;
            if (depth < 0) return false;
        }
        return depth == 0;
    }
};
