#include <algorithm>
#include <tuple>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class MajorityChecker {
    int size;
    // Each node keeps what is left of its stretch after pairing off different values:
    // one value, and how many extra copies of it. The children of a node are 2 * node and 2 * node + 1.
    vector<int> value, extra;
    // Where each value appears, in increasing order.
    unordered_map<int, vector<int>> positions;

    // Equal values add up. Different values cancel one for one, and the larger side keeps the rest.
    static pair<int, int> merge(int v1, int e1, int v2, int e2) {
        if (e1 == 0) return {v2, e2};
        if (e2 == 0) return {v1, e1};
        if (v1 == v2) return {v1, e1 + e2};
        if (e1 >= e2) return {v1, e1 - e2};
        return {v2, e2 - e1};
    }

    // Fills a node from its two children.
    void pull(int node) {
        int a = 2 * node, b = 2 * node + 1;
        tie(value[node], extra[node]) = merge(value[a], extra[a], value[b], extra[b]);
    }

public:
    MajorityChecker(vector<int>& arr) {
        size = 1;
        while (size < (int)arr.size()) size *= 2;
        value.assign(2 * size, 0);
        extra.assign(2 * size, 0);
        for (int i = 0; i < (int)arr.size(); i++) {
            value[size + i] = arr[i];
            extra[size + i] = 1;
            positions[arr[i]].push_back(i);
        }
        for (int node = size - 1; node >= 1; node--) pull(node);
    }

    int query(int left, int right, int threshold) {
        int candidate = 0, candidateExtra = 0;
        int lo = left + size, hi = right + size + 1;
        // Climb from the leaves. Take a node whole when its parent would reach outside the window.
        while (lo < hi) {
            if (lo % 2 == 1) {
                int taken = lo;
                tie(candidate, candidateExtra) = merge(candidate, candidateExtra, value[taken], extra[taken]);
                lo++;
            }
            if (hi % 2 == 1) {
                hi--;
                int taken = hi;
                tie(candidate, candidateExtra) = merge(candidate, candidateExtra, value[taken], extra[taken]);
            }
            lo /= 2;
            hi /= 2;
        }
        // No other value can reach the threshold, so counting this one settles it.
        const vector<int>& pos = positions[candidate];
        int first = lower_bound(pos.begin(), pos.end(), left) - pos.begin();
        int past = upper_bound(pos.begin(), pos.end(), right) - pos.begin();
        int occurrences = past - first;
        return occurrences >= threshold ? candidate : -1;
    }
};
