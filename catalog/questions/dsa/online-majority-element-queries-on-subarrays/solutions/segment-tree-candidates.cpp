#include <algorithm>
#include <tuple>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class MajorityChecker {
    int size;
    // Each node holds a candidate value and a count from pairing off different values inside its range.
    vector<int> value, count;
    unordered_map<int, vector<int>> positions;

    static pair<int, int> merge(int v1, int c1, int v2, int c2) {
        if (c1 == 0) return {v2, c2};
        if (c2 == 0) return {v1, c1};
        if (v1 == v2) return {v1, c1 + c2};
        if (c1 >= c2) return {v1, c1 - c2};
        return {v2, c2 - c1};
    }

    void pull(int node) {
        auto [v, c] = merge(value[2 * node], count[2 * node], value[2 * node + 1], count[2 * node + 1]);
        value[node] = v;
        count[node] = c;
    }

public:
    MajorityChecker(vector<int>& arr) {
        size = 1;
        while (size < (int)arr.size()) size *= 2;
        value.assign(2 * size, 0);
        count.assign(2 * size, 0);
        for (int i = 0; i < (int)arr.size(); i++) {
            value[size + i] = arr[i];
            count[size + i] = 1;
            positions[arr[i]].push_back(i);
        }
        for (int node = size - 1; node >= 1; node--) pull(node);
    }

    int query(int left, int right, int threshold) {
        int v = 0, c = 0;
        int lo = left + size, hi = right + size + 1;
        while (lo < hi) {
            if (lo & 1) {
                tie(v, c) = merge(v, c, value[lo], count[lo]);
                lo++;
            }
            if (hi & 1) {
                hi--;
                tie(v, c) = merge(v, c, value[hi], count[hi]);
            }
            lo >>= 1;
            hi >>= 1;
        }
        auto it = positions.find(v);
        if (it == positions.end()) return -1;
        const vector<int>& pos = it->second;
        int occurrences = upper_bound(pos.begin(), pos.end(), right) - lower_bound(pos.begin(), pos.end(), left);
        return occurrences >= threshold ? v : -1;
    }
};
