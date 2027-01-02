#include <algorithm>
#include <cmath>
#include <functional>
#include <limits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    double minExpectedTime(vector<double>& probs) {
        n = probs.size();
        p = probs;
        sort(p.begin(), p.end(), greater<double>());
        best = numeric_limits<double>::infinity();
        leaves = {{"", 0}};
        grow(0);
        return round(best * 100000) / 100000;
    }

private:
    struct Leaf {
        string code;
        int time;
    };

    int n;
    double best;
    vector<double> p;
    vector<Leaf> leaves;

    // The likeliest symbol takes the quickest code, and so on down.
    void price() {
        vector<Leaf> quickest = leaves;
        sort(quickest.begin(), quickest.end(), [](const Leaf& x, const Leaf& y) { return x.time < y.time; });
        double cost = 0;
        for (int i = 0; i < n; i++) cost += p[i] * quickest[i].time;
        best = min(best, cost);
    }

    // Leaves before i are settled. Leaf i stays a leaf, or splits into an A child and a B child.
    void grow(int i) {
        if (i == (int)leaves.size()) {
            if (i == n) price();
            return;
        }
        grow(i + 1);
        if ((int)leaves.size() < n) {
            Leaf leaf = leaves[i];
            leaves[i] = {leaf.code + "A", leaf.time + 1};
            leaves.insert(leaves.begin() + i + 1, {leaf.code + "B", leaf.time + 2});
            grow(i);
            leaves.erase(leaves.begin() + i + 1);
            leaves[i] = leaf;
        }
    }
};
