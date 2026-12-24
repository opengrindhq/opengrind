#include <vector>
using namespace std;

class MyHashMap {
    // Each pair is {key, value}.
    vector<vector<int>> pairs;

public:
    MyHashMap() {}

    void put(int key, int value) {
        for (int i = 0; i < (int)pairs.size(); i++) {
            vector<int>& pair = pairs[i];
            if (pair[0] == key) {
                pair[1] = value;
                return;
            }
        }
        vector<int> added = {key, value};
        pairs.push_back(added);
    }

    int get(int key) {
        for (int i = 0; i < (int)pairs.size(); i++) {
            const vector<int>& pair = pairs[i];
            if (pair[0] == key) return pair[1];
        }
        return -1;
    }

    void remove(int key) {
        for (int i = 0; i < (int)pairs.size(); i++) {
            const vector<int>& pair = pairs[i];
            if (pair[0] == key) {
                pairs.erase(pairs.begin() + i);
                return;
            }
        }
    }
};
