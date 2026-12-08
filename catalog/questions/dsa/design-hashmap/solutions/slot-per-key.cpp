#include <vector>
using namespace std;

class MyHashMap {
    // The index is the key; -1 marks a key with no value.
    vector<int> values;

public:
    MyHashMap() : values(1000001, -1) {}

    void put(int key, int value) {
        values[key] = value;
    }

    int get(int key) {
        return values[key];
    }

    void remove(int key) {
        values[key] = -1;
    }
};
