#include <vector>
using namespace std;

class RecentCounter {
public:
    RecentCounter() {}

    int ping(int t) {
        int start = t - 3000;  // the oldest time that still counts
        times.push_back(t);
        int count = 0;
        for (int x : times) {
            if (x >= start) count++;
        }
        return count;
    }

private:
    vector<int> times;  // every request ever made
};
