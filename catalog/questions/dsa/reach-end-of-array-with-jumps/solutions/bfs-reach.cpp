#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReachEnd(vector<bool>& cells, int m) {
        int n = cells.size();
        vector<bool> seen(n, false);
        seen[0] = true;
        queue<int> waiting;
        waiting.push(0);
        while (!waiting.empty()) {
            int i = waiting.front();
            waiting.pop();
            if (i == n - 1) return true;
            int right = i + 1;
            int left = i - 1;
            int jump = i + m;
            for (int j : {right, left, jump}) {
                if (j >= 0 && j < n && cells[j] && !seen[j]) {
                    seen[j] = true;
                    waiting.push(j);
                }
            }
        }
        return false;
    }
};
