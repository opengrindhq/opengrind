#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> merge(vector<vector<int>>& intervals) {
        vector<vector<int>> groups = intervals;
        bool changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < (int)groups.size() && !changed; i++) {
                for (int j = i + 1; j < (int)groups.size(); j++) {
                    const vector<int>&a = groups[i], &b = groups[j];
                    if (a[0] <= b[1] && b[0] <= a[1]) {
                        groups[i] = {min(a[0], b[0]), max(a[1], b[1])};
                        groups.erase(groups.begin() + j);
                        changed = true;
                        break;
                    }
                }
            }
        }
        sort(groups.begin(), groups.end());
        return groups;
    }
};
