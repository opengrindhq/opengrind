#include <algorithm>
#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestCommonPrefix(vector<string>& words, int k) {
        int total = 1;
        for (const string& word : words) total += (int)word.size();
        vector<array<int, 26>> next(total);
        for (auto& row : next) row.fill(-1);
        vector<int> depth(total, 0), count(total, 0);
        int nodes = 1;

        vector<vector<int>> paths(words.size());
        for (size_t w = 0; w < words.size(); w++) {
            const string& word = words[w];
            vector<int> path(word.size() + 1, 0);
            int node = 0;
            count[0]++;
            for (size_t t = 0; t < word.size(); t++) {
                int slot = word[t] - 'a';
                if (next[node][slot] == -1) {
                    next[node][slot] = nodes;
                    depth[nodes] = depth[node] + 1;
                    nodes++;
                }
                node = next[node][slot];
                count[node]++;
                path[t + 1] = node;
            }
            paths[w] = path;
        }

        // best[v]: the deepest node in v's subtree with at least k words, or -1.
        vector<int> best(nodes, -1);
        for (int node = nodes - 1; node >= 0; node--) {
            if (count[node] >= k) best[node] = depth[node];
            for (int slot = 0; slot < 26; slot++) {
                int child = next[node][slot];
                if (child != -1) best[node] = max(best[node], best[child]);
            }
        }

        vector<int> answer(words.size(), 0);
        for (size_t w = 0; w < words.size(); w++) {
            const vector<int>& path = paths[w];
            int onPath = 0;   // the longest prefix still shared by k words on the removed word's path
            int offPath = 0;  // the longest one in the branches that leave the path
            for (size_t t = 0; t < path.size(); t++) {
                int node = path[t];
                int left = count[node] - 1;  // the removed word no longer passes through this node
                if (left >= k) onPath = max(onPath, depth[node]);
                int following = t + 1 < path.size() ? path[t + 1] : -1;
                for (int slot = 0; slot < 26; slot++) {
                    int child = next[node][slot];
                    if (child != -1 && child != following) offPath = max(offPath, best[child]);
                }
            }
            answer[w] = max(onPath, offPath);
        }
        return answer;
    }
};
