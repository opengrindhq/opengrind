#include <algorithm>
#include <vector>
using namespace std;

class MyHashSet {
public:
    MyHashSet() : buckets(BUCKETS) {}

    void add(int key) {
        int slot = key % BUCKETS;
        vector<int>& bucket = buckets[slot];
        bool missing = find(bucket.begin(), bucket.end(), key) == bucket.end();
        if (missing) {
            bucket.push_back(key);
        }
    }

    void remove(int key) {
        int slot = key % BUCKETS;
        vector<int>& bucket = buckets[slot];
        auto place = find(bucket.begin(), bucket.end(), key);
        bool present = place != bucket.end();
        if (present) {
            bucket.erase(place);
        }
    }

    bool contains(int key) {
        int slot = key % BUCKETS;
        vector<int>& bucket = buckets[slot];
        return find(bucket.begin(), bucket.end(), key) != bucket.end();
    }

private:
    static const int BUCKETS = 1000;
    vector<vector<int>> buckets;
};
