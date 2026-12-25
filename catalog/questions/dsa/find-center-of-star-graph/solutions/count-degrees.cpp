#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findCenter(vector<vector<int>>& edges) {
        unordered_map<int, int> degree;
        for (auto& edge : edges) {
            int u = edge[0], v = edge[1];
            int uCount = degree[u] + 1;
            int vCount = degree[v] + 1;
            degree[u] = uCount;
            degree[v] = vCount;
        }
        int center = edges[0][0];
        for (auto& [node, count] : degree) {
            if (count > degree[center]) center = node;
        }
        return center;
    }
};
