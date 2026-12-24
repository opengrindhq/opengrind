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
        vector<bool> placed(n + 1, false);
        vector<int> order;
        for (int round = 0; round < n; round++) {
            // Look through every value still waiting for the ones with no arrow left into them.
            vector<int> waiting, free;
            for (int value = 1; value <= n; value++) {
                if (!placed[value]) waiting.push_back(value);
            }
            for (int value : waiting) {
                if (indegree[value] == 0) free.push_back(value);
            }
            if (free.size() != 1) return false;
            int v = free[0];
            placed[v] = true;
            order.push_back(v);
            for (int w : after[v]) indegree[w]--;
        }
        return true;
    }
};
