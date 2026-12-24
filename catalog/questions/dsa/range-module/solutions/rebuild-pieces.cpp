#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class RangeModule {
    // Sorted (start, end) pairs, each one a stretch that is fully tracked.
    vector<pair<int, int>> pieces;

public:
    RangeModule() {}

    void addRange(int left, int right) {
        // Keep the stretches that are clearly apart; merge every stretch that overlaps or touches the new range.
        int low = left, high = right;  // the new range, which grows as stretches join it
        vector<pair<int, int>> kept;
        for (auto [start, end] : pieces) {
            if (end < low || start > high) {
                kept.push_back({start, end});
            } else {
                low = min(low, start);
                high = max(high, end);
            }
        }
        kept.push_back({low, high});
        sort(kept.begin(), kept.end());
        pieces = kept;
    }

    bool queryRange(int left, int right) {
        for (auto [start, end] : pieces) {
            if (start <= left && right <= end) {
                return true;
            }
        }
        return false;
    }

    void removeRange(int left, int right) {
        vector<pair<int, int>> kept;
        for (auto [start, end] : pieces) {
            if (end <= left || start >= right) {
                kept.push_back({start, end});
                continue;
            }
            if (start < left) {
                kept.push_back({start, left});
            }
            if (end > right) {
                kept.push_back({right, end});
            }
        }
        pieces = kept;
    }
};
