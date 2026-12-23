#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

class RandomizedSet {
    vector<int> vals;                // the values, packed with no gaps
    unordered_map<int, int> pos;     // value -> its index in vals

public:
    RandomizedSet() {}

    bool insert(int val) {
        if (pos.count(val)) return false;
        pos[val] = (int)vals.size();
        vals.push_back(val);
        return true;
    }

    bool remove(int val) {
        auto it = pos.find(val);
        if (it == pos.end()) return false;
        int i = it->second;
        pos.erase(it);
        int last = vals.back();
        vals.pop_back();
        // Move the last value into the gap, so the list stays packed.
        if (i < (int)vals.size()) {
            vals[i] = last;
            pos[last] = i;
        }
        return true;
    }

    int getRandom() {
        int pick = rand() % vals.size();
        return vals[pick];
    }
};
