#include <map>
using namespace std;

class RangeModule {
    // Maps the start of each tracked piece to its end. Pieces are sorted and never overlap or touch.
    map<int, int> pieces;

public:
    RangeModule() {}

    void addRange(int left, int right) {
        // The first piece that could overlap or touch starts at or before left, or is the next one after it.
        auto it = pieces.upper_bound(left);
        if (it != pieces.begin()) {
            auto before = it;
            --before;
            if (before->second >= left) {
                it = before;
            }
        }
        while (it != pieces.end() && it->first <= right) {
            left = min(left, it->first);
            right = max(right, it->second);
            it = pieces.erase(it);
        }
        pieces[left] = right;
    }

    bool queryRange(int left, int right) {
        auto it = pieces.upper_bound(left);
        if (it == pieces.begin()) {
            return false;
        }
        --it;
        return it->second >= right;
    }

    void removeRange(int left, int right) {
        // Start at the piece that may cover left, then visit every piece that begins before right.
        auto it = pieces.upper_bound(left);
        if (it != pieces.begin()) {
            auto before = it;
            --before;
            if (before->second > left) {
                it = before;
            }
        }
        while (it != pieces.end() && it->first < right) {
            int start = it->first, end = it->second;
            it = pieces.erase(it);
            if (start < left) {
                pieces[start] = left;
            }
            if (end > right) {
                pieces[right] = end;
            }
        }
    }
};
