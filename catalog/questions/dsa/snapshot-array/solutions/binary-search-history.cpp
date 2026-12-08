#include <algorithm>
#include <vector>
using namespace std;

class SnapshotArray {
    int snaps = 0;  // sets are recorded under the snap that comes next
    vector<vector<int>> ids;
    vector<vector<int>> vals;

public:
    SnapshotArray(int length) : ids(length, vector<int>{0}), vals(length, vector<int>{0}) {}

    void set(int index, int val) {
        if (ids[index].back() == snaps) {
            vals[index].back() = val;
        } else {
            ids[index].push_back(snaps);
            vals[index].push_back(val);
        }
    }

    int snap() { return snaps++; }

    int get(int index, int snap_id) {
        const vector<int>& v = ids[index];
        int pos = upper_bound(v.begin(), v.end(), snap_id) - v.begin() - 1;
        return vals[index][pos];
    }
};
