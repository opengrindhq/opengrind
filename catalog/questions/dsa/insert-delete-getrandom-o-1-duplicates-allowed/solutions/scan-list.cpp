#include <cstdlib>
#include <vector>
using namespace std;

class RandomizedCollection {
    vector<int> vals;  // every copy, in one list

public:
    RandomizedCollection() {}

    bool insert(int val) {
        bool fresh = true;
        for (size_t i = 0; i < vals.size(); i++) {
            if (vals[i] == val) {
                fresh = false;
                break;
            }
        }
        vals.push_back(val);
        return fresh;
    }

    bool remove(int val) {
        for (size_t i = 0; i < vals.size(); i++) {
            if (vals[i] == val) {
                vals.erase(vals.begin() + i);  // every copy after it shifts back one place
                return true;
            }
        }
        return false;
    }

    int getRandom() {
        int pick = rand() % vals.size();
        return vals[pick];
    }
};
