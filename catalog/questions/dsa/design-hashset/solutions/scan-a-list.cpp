#include <algorithm>
#include <vector>
using namespace std;

class MyHashSet {
public:
    MyHashSet() {}

    void add(int key) {
        bool missing = find(keys.begin(), keys.end(), key) == keys.end();
        if (missing) {
            keys.push_back(key);
        }
    }

    void remove(int key) {
        auto place = find(keys.begin(), keys.end(), key);
        bool present = place != keys.end();
        if (present) {
            keys.erase(place);
        }
    }

    bool contains(int key) {
        return find(keys.begin(), keys.end(), key) != keys.end();
    }

private:
    vector<int> keys;
};
