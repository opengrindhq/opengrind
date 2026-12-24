#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool sequenceReconstruction(vector<int>& nums, vector<vector<int>>& sequences) {
        int n = (int)nums.size();
        vector<bool> seen(n + 1, false);
        vector<pair<int, int>> arrows;  // one for each two neighbours inside a list: the first comes before the second
        for (const auto& seq : sequences) {
            for (size_t j = 0; j < seq.size(); j++) {
                seen[seq[j]] = true;
                if (j > 0) arrows.push_back({seq[j - 1], seq[j]});
            }
        }
        // A value no list mentions is not needed, so a shorter sequence than nums exists.
        for (int value = 1; value <= n; value++) {
            if (!seen[value]) return false;
        }
        vector<vector<int>> after(n + 1);
        vector<int> indegree(n + 1, 0);
        for (const auto& [a, b] : arrows) {
            after[a].push_back(b);
            indegree[b]++;
        }
        vector<int> queue;
        for (int value = 1; value <= n; value++) {
            if (indegree[value] == 0) queue.push_back(value);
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
