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
        auto &own = slots[val];
        bool fresh = own.empty();
        own.insert((int)vals.size());
        vals.push_back(val);
        return fresh;
    }

    bool remove(int val) {
        auto it = slots.find(val);
        if (it == slots.end()) return false;
        auto &own = it->second;
        int i = *own.begin();  // any copy of val will do
        own.erase(own.begin());
        int last = (int)vals.size() - 1;
        if (i != last) {
            // Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            int moved = vals[last];
            vals[i] = moved;
            auto &other = slots[moved];
            other.erase(last);
            other.insert(i);
        }
        vals.pop_back();
        if (own.empty()) slots.erase(val);
        return true;
    }

    int getRandom() {
        int pick = rand() % vals.size();
        return vals[pick];
    }
};
