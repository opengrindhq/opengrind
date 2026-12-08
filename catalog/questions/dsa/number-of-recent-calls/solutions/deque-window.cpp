#include <deque>
using namespace std;

class RecentCounter {
public:
    RecentCounter() {}

    int ping(int t) {
        recent.push_back(t);
        while (recent.front() < t - 3000) recent.pop_front();
        return (int)recent.size();
    }

private:
    deque<int> recent;
};
