#include <vector>
using namespace std;

class Solution {
public:
    bool sequenceReconstruction(vector<int>& nums, vector<vector<int>>& sequences) {
        int n = (int)nums.size();
        vector<vector<int>> after(n + 1);
        vector<int> indegree(n + 1, 0);
        vector<bool> seen(n + 1, false);
        for (const auto& seq : sequences) {
            for (size_t i = 0; i < seq.size(); i++) {
                seen[seq[i]] = true;
                if (i > 0) {
                    after[seq[i - 1]].push_back(seq[i]);
                    indegree[seq[i]]++;
                }
            }
        }
        // A value no list mentions is not needed, so a shorter sequence than nums exists.
        for (int v = 1; v <= n; v++) {
            if (!seen[v]) return false;
        }
        vector<int> queue;
        for (int v = 1; v <= n; v++) {
            if (indegree[v] == 0) queue.push_back(v);
        }
        size_t head = 0;
        while (head < queue.size()) {
            // Two values free at once could go in either order: two shortest sequences.
            if (queue.size() - head > 1) return false;
            int v = queue[head++];
            for (int w : after[v]) {
                if (--indegree[w] == 0) queue.push_back(w);
            }
        }
        return (int)head == n;
    }
};
