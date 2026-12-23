#include <vector>
using namespace std;

class SnapshotArray {
    int snap_count = 0;  // sets are recorded under the snap that comes next
    vector<vector<int>> snap_ids;
    vector<vector<int>> values;

public:
    SnapshotArray(int length) : snap_ids(length, vector<int>{0}), values(length, vector<int>{0}) {}

    void set(int index, int val) {
        if (snap_ids[index].back() == snap_count) {
            values[index].back() = val;
        } else {
            snap_ids[index].push_back(snap_count);
            values[index].push_back(val);
        }
    }

    int snap() { return snap_count++; }

    int get(int index, int snap_id) {
        const vector<int>& ids = snap_ids[index];
        // the last position whose snap id is at or before snap_id
        int lo = 0, hi = (int)ids.size() - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (ids[mid] <= snap_id) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return values[index][lo];
    }
};
