#include <algorithm>
#include <cstdlib>
#include <queue>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int minOperations(string initial, string target) {
        string x = initial, y = target;
        sort(x.begin(), x.end());
        sort(y.begin(), y.end());
        if (x != y) return -1;
        int n = initial.size();
        unordered_map<string, int> dist;
        std::queue<string> queue;
        dist[initial] = 0;
        queue.push(initial);
        int steps[4] = {-2, -1, 1, 2};
        while (!queue.empty()) {
            string cur = queue.front();
            queue.pop();
            int moves = dist[cur];
            if (cur == target) return moves;
            int farther = moves + 1;  // what a new string costs when reached from here
            int blank = cur.find('_');
            for (int step : steps) {
                int j = blank + step;
                if (j < 0 || j >= n) continue;
                char land = cur[j];
                if (abs(step) == 2) {
                    char over = cur[blank + step / 2];
                    if (over == land) continue;  // a jump needs two different letters
                }
                string nxt = cur;
                swap(nxt[blank], nxt[j]);
                if (!dist.count(nxt)) {
                    dist[nxt] = farther;
                    queue.push(nxt);
                }
            }
        }
        return -1;
    }
};
