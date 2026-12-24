#include <algorithm>
#include <vector>
using namespace std;

class RecentCounter {
public:
    RecentCounter() {}

    int ping(int t) {
        int start = t - 3000;  // the oldest time that still counts
        times.push_back(t);
        // How many times are before start.
        int old = (int)(lower_bound(times.begin(), times.end(), start) - times.begin());
        int count = (int)times.size() - old;
        return count;
    }

private:
    vector<int> times;  // strictly increasing, so it stays sorted
};
