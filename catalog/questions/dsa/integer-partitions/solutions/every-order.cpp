#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> partitions(int n) {
        set<vector<int>> found;
        vector<int> order;
        walk(n, order, found);
        return vector<vector<int>>(found.begin(), found.end());
    }

private:
    void walk(int remaining, vector<int>& order, set<vector<int>>& found) {
        if (remaining == 0) {
            // Every order of the same parts sorts the same way, so the set keeps it once.
            vector<int> combo = order;
            sort(combo.begin(), combo.end());
            found.insert(combo);
            return;
        }
        for (int part = 1; part <= remaining; part++) {
            order.push_back(part);
            walk(remaining - part, order, found);
            order.pop_back();
        }
    }
};
