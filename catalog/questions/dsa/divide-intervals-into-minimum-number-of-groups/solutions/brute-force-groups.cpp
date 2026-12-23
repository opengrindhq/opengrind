#include <vector>
#include <algorithm>

using namespace std;

class Solution {
public:
    int minGroups(vector<vector<int>>& intervals) {
        vector<vector<int>> sortedIvs = intervals;
        sort(sortedIvs.begin(), sortedIvs.end());
        vector<int> groups; // for each group, the end of its latest interval
        for (auto& iv : sortedIvs) {
            int start = iv[0], end = iv[1];
            bool placed = false;
            for (int i = 0; i < (int)groups.size(); i++) {
                int lastEnd = groups[i];
                if (lastEnd < start) {
                    groups[i] = end;
                    placed = true;
                    break;
                }
            }
            if (!placed) {
                groups.push_back(end); // every group covers start: open a new one
            }
        }
        return (int)groups.size();
    }
};
