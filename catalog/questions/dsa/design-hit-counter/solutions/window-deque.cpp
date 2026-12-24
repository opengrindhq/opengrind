#include <deque>
using namespace std;

class HitCounter {
    deque<int> hits;  // hits in arrival order, oldest at the front

public:
    HitCounter() {}

    void hit(int timestamp) {
        hits.push_back(timestamp);
    }

    int getHits(int timestamp) {
        int cutoff = timestamp - 300;  // a hit at or before this second is too old
        while (!hits.empty() && hits.front() <= cutoff) {
            hits.pop_front();
        }
        int count = (int)hits.size();
        return count;
    }
};
