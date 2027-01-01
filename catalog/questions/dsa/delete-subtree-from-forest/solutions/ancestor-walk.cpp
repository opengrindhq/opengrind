#include <vector>
using namespace std;

class Solution {
public:
    vector<int> deleteSubtree(vector<int>& parents, int target) {
        int n = parents.size();
        vector<int> kept;
        for (int i = 0; i < n; i++) {
            int node = i;
            bool doomed = false;
            while (node != -1) {
                if (node == target) {
                    doomed = true;
                    break;
                }
                node = parents[node];
            }
            if (!doomed) kept.push_back(i);
        }
        return kept;
    }
};
