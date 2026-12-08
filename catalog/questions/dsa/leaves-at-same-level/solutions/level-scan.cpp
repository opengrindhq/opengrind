#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    bool leavesSameLevel(vector<int>& values) {
        int n = values.size();
        vector<int> reals;
        for (int j = 0; j < n; j++) {
            if (values[j] != -1) reals.push_back(j);
        }
        vector<int> depth(n, 0);
        for (int k = 1; k < (int)reals.size(); k++) {
            int j = reals[k];
            depth[j] = depth[reals[(j - 1) / 2]] + 1;
        }
        set<int> leafDepths;
        for (int k = 0; k < (int)reals.size(); k++) {
            int left = 2 * k + 1, right = 2 * k + 2;
            bool noLeft = left >= n || values[left] == -1;
            bool noRight = right >= n || values[right] == -1;
            if (noLeft && noRight) leafDepths.insert(depth[reals[k]]);
        }
        return leafDepths.size() == 1;
    }
};
