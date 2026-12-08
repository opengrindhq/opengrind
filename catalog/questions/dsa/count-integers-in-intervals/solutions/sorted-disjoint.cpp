#include <algorithm>
#include <vector>
using namespace std;

class CountIntervals {
    // Stored intervals, sorted and disjoint: starts[i] .. ends[i].
    vector<int> starts, ends;
    long long total = 0;

public:
    CountIntervals() {}

    void add(int left, int right) {
        int first = lower_bound(ends.begin(), ends.end(), left) - ends.begin();
        int last = upper_bound(starts.begin(), starts.end(), right) - starts.begin();
        if (first == last) {
            starts.insert(starts.begin() + first, left);
            ends.insert(ends.begin() + first, right);
            total += (long long)right - left + 1;
            return;
        }
        int lo = min(left, starts[first]);
        int hi = max(right, ends[last - 1]);
        long long removed = 0;
        for (int i = first; i < last; i++) removed += (long long)ends[i] - starts[i] + 1;
        starts[first] = lo;
        ends[first] = hi;
        starts.erase(starts.begin() + first + 1, starts.begin() + last);
        ends.erase(ends.begin() + first + 1, ends.begin() + last);
        total += (long long)hi - lo + 1 - removed;
    }

    int count() { return (int)total; }
};
