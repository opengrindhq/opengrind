#include <queue>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minMultiplications(vector<int>& arr, int start, int end) {
        if (start == end) return 0;
        set<int> multipliers(arr.begin(), arr.end());
        vector<int> dist(100000, -1);
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        while (!q.empty()) {
            int value = q.front();
            q.pop();
            for (int m : multipliers) {
                int nxt = (int)((long long)value * m % 100000);
                if (dist[nxt] == -1) {
                    dist[nxt] = dist[value] + 1;
                    if (nxt == end) return dist[nxt];
                    q.push(nxt);
                }
            }
        }
        return -1;
    }
};
