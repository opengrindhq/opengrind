#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> partitionIntoParts(int n, int m) {
        set<vector<int>> found;
        vector<int> order;
        build(n, m, order, found);
        return vector<vector<int>>(found.begin(), found.end());
    }

private:
    void build(int remaining, int partsLeft, vector<int>& order, set<vector<int>>& found) {
        if (partsLeft == 1) {
            // The last part takes all that is left. Every order of the same parts sorts the same way.
            vector<int> combo = order;
            combo.push_back(remaining);
            sort(combo.begin(), combo.end());
            found.insert(combo);
            return;
        }
        // Leave at least 1 for each later part.
        for (int part = 1; part <= remaining - partsLeft + 1; part++) {
            order.push_back(part);
            build(remaining - part, partsLeft - 1, order, found);
            order.pop_back();
        }
    }
};
