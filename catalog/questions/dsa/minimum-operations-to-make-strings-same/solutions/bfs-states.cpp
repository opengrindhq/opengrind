#include <algorithm>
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
        queue<string> q;
        dist[initial] = 0;
        q.push(initial);
        int steps[4] = {-2, -1, 1, 2};
        while (!q.empty()) {
            string cur = q.front();
            q.pop();
            int d0 = dist[cur];
            if (cur == target) return d0;
            int blank = cur.find('_');
            for (int step : steps) {
                int j = blank + step;
                if (j < 0 || j >= n) continue;
                if ((step == 2 || step == -2) && cur[blank + step / 2] == cur[j]) continue;
                string s = cur;
                swap(s[blank], s[j]);
                if (!dist.count(s)) {
                    dist[s] = d0 + 1;
                    q.push(s);
                }
            }
        }
        return -1;
    }
};
