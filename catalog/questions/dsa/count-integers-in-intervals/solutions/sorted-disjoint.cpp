#include <algorithm>
#include <vector>
using namespace std;

class CountIntervals {
    // Piece i runs from starts[i] to ends[i]. Pieces are sorted, and no two share an integer.
    vector<int> starts, ends;
    int total = 0;  // how many integers the pieces hold

public:
    CountIntervals() {}

    void add(int left, int right) {
        // First piece that ends at left or later, and first piece that starts after right.
        int first = lower_bound(ends.begin(), ends.end(), left) - ends.begin();
        int stop = upper_bound(starts.begin(), starts.end(), right) - starts.begin();
        int gained;
        if (first == stop) {
            gained = right - left + 1;
            starts.insert(starts.begin() + first, left);
            ends.insert(ends.begin() + first, right);
        } else {
            int last = stop - 1;
            int lo = min(left, starts[first]);
            int hi = max(right, ends[last]);
            int removed = 0;
            for (int i = first; i < stop; i++) removed += ends[i] - starts[i] + 1;
            int joined = hi - lo + 1;
            gained = joined - removed;
            starts[first] = lo;
            ends[first] = hi;
            starts.erase(starts.begin() + first + 1, starts.begin() + stop);
            ends.erase(ends.begin() + first + 1, ends.begin() + stop);
        }
        total += gained;
    }

    int count() { return total; }
};
