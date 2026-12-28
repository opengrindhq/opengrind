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
            for (int child : children[order[k]]) order.push_back(child);
        // Going backwards, every child is finished before its parent.
        vector<long long> size(n, 1);
        for (int k = n - 1; k >= 1; k--) {
            int node = order[k];
            int parent = parents[node];
            size[parent] += size[node];
        }
        long long best = 0;
        int count = 0;
        for (int removed = 0; removed < n; removed++) {
            long long score = 1;
            for (int child : children[removed]) score *= size[child];
            long long above = n - size[removed];
            if (above > 0) score *= above;  // nothing is above the root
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
