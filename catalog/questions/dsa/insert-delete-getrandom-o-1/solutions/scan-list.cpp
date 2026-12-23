#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class RandomizedSet {
    vector<int> vals;

public:
    RandomizedSet() {}

    bool insert(int val) {
        if (find(vals.begin(), vals.end(), val) != vals.end()) return false;
        vals.push_back(val);
        return true;
    }

    bool remove(int val) {
        auto it = find(vals.begin(), vals.end(), val);
        if (it == vals.end()) return false;
        int i = (int)(it - vals.begin());
        vals.erase(vals.begin() + i);  // every value after it shifts one place left
        return true;
    }

    int getRandom() {
        int pick = rand() % vals.size();
        return vals[pick];
    }
};
