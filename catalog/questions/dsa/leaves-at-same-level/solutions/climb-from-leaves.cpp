#include <unordered_set>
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
        unordered_set<int> leafDepths;
        for (int k = 0; k < (int)reals.size(); k++) {
            int left = 2 * k + 1, right = 2 * k + 2;
            bool noLeft = left >= n || values[left] == -1;
            bool noRight = right >= n || values[right] == -1;
            bool isLeaf = noLeft && noRight;
            if (isLeaf) {
                int leaf = reals[k];
                int entry = leaf;
                int steps = 0;
                while (entry != 0) {
                    int parent = (entry - 1) / 2;
                    entry = reals[parent];
                    steps++;
                }
                leafDepths.insert(steps);
            }
        }
        return leafDepths.size() == 1;
    }
};
