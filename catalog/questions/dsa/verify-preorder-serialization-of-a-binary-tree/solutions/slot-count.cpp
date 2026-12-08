#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    bool isValidSerialization(string preorder) {
        int waiting = 1;  // the place for the root
        stringstream items(preorder);
        string item;
        while (getline(items, item, ',')) {
            if (waiting == 0) return false;  // an item with nowhere to go
            waiting--;  // this item fills one waiting place
            if (item != "#") waiting += 2;  // a real value opens places for its two children
        }
        return waiting == 0;
    }
};
