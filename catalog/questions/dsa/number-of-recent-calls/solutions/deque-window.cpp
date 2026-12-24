#include <deque>
using namespace std;

class RecentCounter {
public:
    RecentCounter() {}

    int ping(int t) {
        int start = t - 3000;  // the oldest time that still counts
        recent.push_back(t);
        while (recent.front() < start) recent.pop_front();
        int count = (int)recent.size();
        return count;
    }

private:
    deque<int> recent;  // the times still in range, oldest at the front
};
