#include <vector>
using namespace std;

class FrontMiddleBackQueue {
    vector<int> items;

    int take(int place) {
        int val = items[place];
        items.erase(items.begin() + place);
        return val;
    }

public:
    FrontMiddleBackQueue() {}

    void pushFront(int val) {
        int place = 0;
        items.insert(items.begin() + place, val);
    }

    void pushMiddle(int val) {
        int place = (int)items.size() / 2;
        items.insert(items.begin() + place, val);
    }

    void pushBack(int val) {
        int place = (int)items.size();
        items.insert(items.begin() + place, val);
    }

    int popFront() {
        if (items.empty()) return -1;
        int place = 0;
        return take(place);
    }

    int popMiddle() {
        if (items.empty()) return -1;
        int place = ((int)items.size() - 1) / 2;  // the frontmost of the two middle items when the count is even
        return take(place);
    }

    int popBack() {
        if (items.empty()) return -1;
        int place = (int)items.size() - 1;
        return take(place);
    }
};
