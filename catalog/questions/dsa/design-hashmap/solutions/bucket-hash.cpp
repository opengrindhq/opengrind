#include <vector>
using namespace std;

class MyHashMap {
    static const int BUCKETS = 1000;
    // Each bucket is a list of {key, value} pairs.
    vector<vector<vector<int>>> _buckets;

public:
    MyHashMap() : _buckets(BUCKETS) {}

    void put(int key, int value) {
        int place = key % BUCKETS;
        vector<vector<int>>& bucket = _buckets[place];
        for (int i = 0; i < (int)bucket.size(); i++) {
            vector<int>& pair = bucket[i];
            if (pair[0] == key) {
                pair[1] = value;
                return;
            }
        }
        vector<int> added = {key, value};
        bucket.push_back(added);
    }

    int get(int key) {
        int place = key % BUCKETS;
        const vector<vector<int>>& bucket = _buckets[place];
        for (int i = 0; i < (int)bucket.size(); i++) {
            const vector<int>& pair = bucket[i];
            if (pair[0] == key) return pair[1];
        }
        return -1;
    }

    void remove(int key) {
        int place = key % BUCKETS;
        vector<vector<int>>& bucket = _buckets[place];
        for (int i = 0; i < (int)bucket.size(); i++) {
            const vector<int>& pair = bucket[i];
            if (pair[0] == key) {
                bucket.erase(bucket.begin() + i);
                return;
            }
        }
    }
};
