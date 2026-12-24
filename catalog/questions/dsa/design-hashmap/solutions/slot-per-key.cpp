#include <vector>
using namespace std;

class MyHashMap {
    // The index is the key; -1 marks a key with no value.
    vector<int> _values;

public:
    MyHashMap() {
        int missing = -1;
        _values.assign(1000001, missing);
    }

    void put(int key, int value) {
        _values[key] = value;
    }

    int get(int key) {
        int value = _values[key];
        return value;
    }

    void remove(int key) {
        int missing = -1;
        _values[key] = missing;
    }
};
