#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> groupThePeople(vector<int>& groupSizes) {
        int n = groupSizes.size();
        vector<bool> placed(n, false);
        vector<vector<int>> groups;
        for (int i = 0; i < n; i++) {
            if (placed[i]) continue;
            int size = groupSizes[i];
            vector<int> group = {i};
            placed[i] = true;
            for (int j = i + 1; j < n; j++) {
                if ((int)group.size() == size) break;
                if (!placed[j] && groupSizes[j] == size) {
                    placed[j] = true;
                    group.push_back(j);
                }
            }
            groups.push_back(group);
        }
        return groups;
    }
};
