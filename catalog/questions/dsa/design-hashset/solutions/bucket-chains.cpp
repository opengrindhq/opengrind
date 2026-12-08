#include <algorithm>
#include <vector>
using namespace std;

class MyHashSet {
public:
    MyHashSet() : buckets(1000) {}

    void add(int key) {
        vector<int>& bucket = buckets[key % 1000];
        if (find(bucket.begin(), bucket.end(), key) == bucket.end()) {
            bucket.push_back(key);
        }
    }

    void remove(int key) {
        vector<int>& bucket = buckets[key % 1000];
        auto it = find(bucket.begin(), bucket.end(), key);
        if (it != bucket.end()) {
            bucket.erase(it);
        }
    }

    bool contains(int key) {
        vector<int>& bucket = buckets[key % 1000];
        return find(bucket.begin(), bucket.end(), key) != bucket.end();
    }

private:
    vector<vector<int>> buckets;
};
