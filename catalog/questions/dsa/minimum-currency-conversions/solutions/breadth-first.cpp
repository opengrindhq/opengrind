#include <queue>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minConversions(vector<string>& fromCodes, vector<string>& toCodes, string source, string target) {
        if (source == target) return 0;
        unordered_map<string, vector<string>> graph;
        for (size_t i = 0; i < fromCodes.size(); i++) graph[fromCodes[i]].push_back(toCodes[i]);
        unordered_map<string, int> dist;
        dist[source] = 0;
        queue<string> q;
        q.push(source);
        while (!q.empty()) {
            string cur = q.front();
            q.pop();
            for (const string& nxt : graph[cur]) {
                if (!dist.count(nxt)) {
                    dist[nxt] = dist[cur] + 1;
                    if (nxt == target) return dist[nxt];
                    q.push(nxt);
                }
            }
        }
        return -1;
    }
};
