#include <vector>
using namespace std;

class Solution {
public:
    vector<int> loudAndRich(vector<vector<int>>& richer, vector<int>& quiet) {
        int n = quiet.size();
        vector<vector<int>> above(n);
        for (auto& pair : richer) above[pair[1]].push_back(pair[0]);
        vector<int> answer;
        for (int x = 0; x < n; x++) {
            vector<bool> found(n, false);
            found[x] = true;
            vector<int> group = {x}; // everyone guaranteed at least as rich as x
            int best = x;
            for (size_t i = 0; i < group.size(); i++) { // the group grows while we read it
                int person = group[i];
                if (quiet[person] < quiet[best]) best = person;
                for (int a : above[person]) {
                    if (!found[a]) {
                        found[a] = true;
                        group.push_back(a);
                    }
                }
            }
            answer.push_back(best);
        }
        return answer;
    }
};
