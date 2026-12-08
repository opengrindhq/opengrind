#include <vector>
using namespace std;

class Solution {
public:
    int countHighestScoreNodes(vector<int>& parents) {
        int n = parents.size();
        vector<vector<int>> children(n);
        for (int i = 1; i < n; i++) children[parents[i]].push_back(i);
        // Breadth-first order: every node comes after its parent.
        vector<int> order = {0};
        for (size_t k = 0; k < order.size(); k++)
            for (int c : children[order[k]]) order.push_back(c);
        // Going backwards, every child is finished before its parent.
        vector<long long> size(n, 1);
        for (int k = n - 1; k >= 1; k--) size[parents[order[k]]] += size[order[k]];
        long long best = 0;
        int count = 0;
        for (int v = 0; v < n; v++) {
            long long score = 1;
            for (int c : children[v]) score *= size[c];
            long long up = n - size[v];
            if (up > 0) score *= up;
            if (score > best) {
                best = score;
                count = 1;
            } else if (score == best) {
                count++;
            }
        }
        return count;
    }
};
