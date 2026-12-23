#include <utility>
#include <vector>
using namespace std;

class SnapshotArray {
    int snap_count = 0;  // sets are recorded under the snap that comes next
    vector<vector<pair<int, int>>> history;

public:
    SnapshotArray(int length) : history(length, vector<pair<int, int>>{{0, 0}}) {}

    void set(int index, int val) {
        auto& past = history[index];
        if (past.back().first == snap_count) {
            past.back().second = val;
        } else {
            past.push_back({snap_count, val});
        }
    }

    int snap() {
        snap_count++;
        return snap_count - 1;
    }

    int get(int index, int snap_id) {
        const auto& past = history[index];
        for (int pos = (int)past.size() - 1; pos >= 0; pos--) {
            auto [taken_at, val] = past[pos];
            if (taken_at <= snap_id) return val;
        }
        return 0;
    }
};
