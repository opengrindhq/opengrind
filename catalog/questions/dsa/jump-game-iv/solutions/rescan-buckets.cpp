#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minJumps(vector<int>& arr) {
        int n = (int)arr.size();
        unordered_map<int, vector<int>> byValue;
        for (int at = 0; at < n; at++) byValue[arr[at]].push_back(at);
        vector<int> dist(n, -1);  // fewest jumps to each index; -1 means not reached yet
        dist[0] = 0;
        std::queue<int> queue;
        queue.push(0);
        while (!queue.empty()) {
            int i = queue.front();
            queue.pop();
            const vector<int>& group = byValue[arr[i]];
            if (i == n - 1) return dist[i];
            for (int j : {i - 1, i + 1}) {
                if (j >= 0 && j < n && dist[j] < 0) {
                    dist[j] = dist[i] + 1;
                    queue.push(j);
                }
            }
            // Every index reads its whole group again, even the members already reached.
            for (int j : group) {
                if (dist[j] < 0) {
                    dist[j] = dist[i] + 1;
                    queue.push(j);
                }
            }
        }
        return -1;
    }
};
