#include <vector>
using namespace std;

class StreamSet {
public:
    StreamSet() {}
    void add(int value) { items.push_back(value); }
    bool contains(int value) {
        for (int item : items) {
            if (item == value) return true;
        }
        return false;
    }
private:
    vector<int> items;
};
