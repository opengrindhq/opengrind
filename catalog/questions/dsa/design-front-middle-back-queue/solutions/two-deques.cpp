#include <deque>
using namespace std;

class FrontMiddleBackQueue {
    // The front part holds the first ceil(n / 2) items, so its last item is the middle.
    deque<int> front, back;

    void rebalance() {
        if (front.size() > back.size() + 1) {
            back.push_front(front.back());
            front.pop_back();
        } else if (front.size() < back.size()) {
            front.push_back(back.front());
            back.pop_front();
        }
    }

public:
    FrontMiddleBackQueue() {}

    void pushFront(int val) {
        front.push_front(val);
        rebalance();
    }

    void pushMiddle(int val) {
        if (front.size() == back.size()) {
            front.push_back(val);
        } else {
            // The old middle moves across the cut, and the new item takes its place.
            back.push_front(front.back());
            front.pop_back();
            front.push_back(val);
        }
    }

    void pushBack(int val) {
        back.push_back(val);
        rebalance();
    }

    int popFront() {
        if (front.empty()) return -1;
        int val = front.front();
        front.pop_front();
        rebalance();
        return val;
    }

    int popMiddle() {
        if (front.empty()) return -1;
        int val = front.back();
        front.pop_back();
        rebalance();
        return val;
    }

    int popBack() {
        int val;
        if (!back.empty()) {
            val = back.back();
            back.pop_back();
        } else if (!front.empty()) {
            val = front.back();
            front.pop_back();
        } else {
            return -1;
        }
        rebalance();
        return val;
    }
};
