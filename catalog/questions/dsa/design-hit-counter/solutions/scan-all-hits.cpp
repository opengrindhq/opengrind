#include <vector>
using namespace std;

class HitCounter {
    vector<int> hits;  // every hit ever recorded

public:
    HitCounter() {}

    void hit(int timestamp) {
        hits.push_back(timestamp);
    }

    int getHits(int timestamp) {
        int cutoff = timestamp - 300;  // a hit at or before this second is too old
        int count = 0;
        for (int t : hits) {
            if (cutoff < t && t <= timestamp) count++;
        }
        return count;
    }
};
