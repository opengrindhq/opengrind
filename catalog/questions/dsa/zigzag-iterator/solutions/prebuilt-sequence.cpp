#include <vector>
using namespace std;

class ZigzagIterator {
    vector<int> items;  // every value, in the order it comes out
    size_t pos = 0;

public:
    ZigzagIterator(vector<int>& v1, vector<int>& v2) {
        size_t i = 0, j = 0;
        int turn = 0;
        while (i < v1.size() || j < v2.size()) {
            if ((turn == 0 && i < v1.size()) || j >= v2.size()) {
                items.push_back(v1[i]);
                i++;
            } else {
                items.push_back(v2[j]);
                j++;
            }
            turn = 1 - turn;
        }
    }

    bool hasNext() {
        return pos < items.size();
    }

    int next() {
        int value = items[pos];
        pos++;
        return value;
    }
};
