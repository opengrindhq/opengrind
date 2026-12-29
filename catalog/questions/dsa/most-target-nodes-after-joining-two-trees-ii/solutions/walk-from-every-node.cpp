#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxTargetNodes(vector<vector<int>>& edges1, vector<vector<int>>& edges2) {
        vector<vector<int>> links1 = neighbours(edges1);
        vector<vector<int>> links2 = neighbours(edges2);
        vector<int> ownCounts;
        for (int i = 0; i < (int)links1.size(); i++) {
            int own = 0;
            for (int d : walk(links1, i)) {
                if (d % 2 == 0) own++;
            }
            ownCounts.push_back(own);
        }
        int bestGain = 0;
        for (int partner = 0; partner < (int)links2.size(); partner++) {
            int gain = 0;
            for (int d : walk(links2, partner)) {
                // i is one edge away from its partner, so it is one step further from every node than the partner is.
                int fromI = d + 1;
                if (fromI % 2 == 0) gain++;
            }
            bestGain = max(bestGain, gain);
        }
        vector<int> answer;
        for (int own : ownCounts) answer.push_back(own + bestGain);
        return answer;
    }

private:
    static vector<vector<int>> neighbours(const vector<vector<int>>& edges) {
        vector<vector<int>> links(edges.size() + 1);
        for (const auto& e : edges) {
            links[e[0]].push_back(e[1]);
            links[e[1]].push_back(e[0]);
        }
        return links;
    }

    // The number of steps from start to every node of its tree.
    static vector<int> walk(const vector<vector<int>>& links, int start) {
        vector<int> dist(links.size(), -1);
        dist[start] = 0;
        vector<int> queue = {start};
        for (size_t head = 0; head < queue.size(); head++) {
            int v = queue[head];
            for (int u : links[v]) {
                if (dist[u] < 0) {
                    dist[u] = dist[v] + 1;
                    queue.push_back(u);
                }
            }
        }
        return dist;
    }
};
