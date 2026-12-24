#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumDetonation(vector<vector<int>>& bombs) {
        int n = bombs.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            vector<bool> seen(n, false);
            queue<int> queue;
            seen[start] = true;
            queue.push(start);
            int count = 0;
            while (!queue.empty()) {
                int i = queue.front();
                queue.pop();
                count++;
                for (int j = 0; j < n; j++) {
                    if (seen[j]) continue;
                    long long dx = (long long)bombs[i][0] - bombs[j][0];
                    long long dy = (long long)bombs[i][1] - bombs[j][1];
                    long long r = bombs[i][2];
                    if (dx * dx + dy * dy <= r * r) {
                        seen[j] = true;
                        queue.push(j);
                    }
                }
            }
            best = max(best, count);
        }
        return best;
    }
};
