#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReachEnd(vector<bool>& cells, int m) {
        int n = cells.size();
        vector<bool> seen(n, false);
        seen[0] = true;
        queue<int> q;
        q.push(0);
        while (!q.empty()) {
            int i = q.front();
            q.pop();
            if (i == n - 1) return true;
            int next[3] = {i + 1, i - 1, i + m};
            for (int j : next) {
                if (j >= 0 && j < n && cells[j] && !seen[j]) {
                    seen[j] = true;
                    q.push(j);
                }
            }
        }
        return false;
    }
};
