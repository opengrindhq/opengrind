#include <iterator>
#include <list>
#include <unordered_map>
using namespace std;

class LFUCache {
    int capacity;
    int minCount = 0;
    unordered_map<int, int> values;                   // key -> value
    unordered_map<int, int> counts;                   // key -> use count
    unordered_map<int, list<int>> buckets;            // use count -> its keys, least recently used at the front
    unordered_map<int, list<int>::iterator> where;    // key -> its place in its bucket

    void use(int key) {
        int count = counts[key];
        auto& bucket = buckets[count];
        bucket.erase(where[key]);
        if (bucket.empty()) {
            buckets.erase(count);
            if (minCount == count) minCount = count + 1;
        }
        counts[key] = count + 1;
        buckets[count + 1].push_back(key);
        where[key] = prev(buckets[count + 1].end());
    }

public:
    LFUCache(int capacity) : capacity(capacity) {}

    int get(int key) {
        if (!values.count(key)) return -1;
        use(key);
        return values[key];
    }

    void put(int key, int value) {
        if (values.count(key)) {
            values[key] = value;
            use(key);
            return;
        }
        if ((int)values.size() >= capacity) {
            auto& bucket = buckets[minCount];
            int victim = bucket.front();
            bucket.pop_front();
            if (bucket.empty()) buckets.erase(minCount);
            values.erase(victim);
            counts.erase(victim);
            where.erase(victim);
        }
        values[key] = value;
        counts[key] = 1;
        buckets[1].push_back(key);
        where[key] = prev(buckets[1].end());
        minCount = 1;
    }
};
