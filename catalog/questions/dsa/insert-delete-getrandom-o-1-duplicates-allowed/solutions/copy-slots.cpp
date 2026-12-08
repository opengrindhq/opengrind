#include <cstdlib>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class RandomizedCollection {
    vector<int> vals;                              // every copy, packed with no gaps
    unordered_map<int, unordered_set<int>> slots;  // value -> positions in vals that hold a copy of it

public:
    RandomizedCollection() {}

    bool insert(int val) {
        auto &s = slots[val];
        s.insert((int)vals.size());
        vals.push_back(val);
        return s.size() == 1;
    }

    bool remove(int val) {
        auto it = slots.find(val);
        if (it == slots.end() || it->second.empty()) return false;
        auto &s = it->second;
        int i = *s.begin();  // any copy of val will do
        s.erase(s.begin());
        int last = (int)vals.size() - 1;
        if (i != last) {
            // Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            int moved = vals[last];
            vals[i] = moved;
            slots[moved].erase(last);
            slots[moved].insert(i);
        }
        vals.pop_back();
        if (s.empty()) slots.erase(val);
        return true;
    }

    int getRandom() {
        return vals[rand() % vals.size()];
    }
};
