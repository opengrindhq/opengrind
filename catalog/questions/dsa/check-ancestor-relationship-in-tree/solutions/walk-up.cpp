#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> isAncestor(vector<int>& parent, vector<int>& xs, vector<int>& ys) {
        vector<bool> result;
        for (size_t i = 0; i < xs.size(); i++) {
            int x = xs[i], y = ys[i];
            int v = y;
            bool found = false;
            while (v != -1) {
                if (v == x) {
                    found = true;
                    break;
                }
                v = parent[v];
            }
            result.push_back(found);
        }
        return result;
    }
};
