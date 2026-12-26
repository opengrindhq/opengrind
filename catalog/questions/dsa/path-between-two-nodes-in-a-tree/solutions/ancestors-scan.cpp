#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathBetween(vector<int>& parent, int n1, int n2) {
        vector<int> ancestors, below;
        for (int x = n1; x != -1; x = parent[x]) ancestors.push_back(x);
        int y = n2;
        auto found = find(ancestors.begin(), ancestors.end(), y);
        while (found == ancestors.end()) {
            below.push_back(y);
            y = parent[y];
            found = find(ancestors.begin(), ancestors.end(), y);
        }
        vector<int> up(ancestors.begin(), found + 1);
        up.insert(up.end(), below.rbegin(), below.rend());
        return up;
    }
};
