#include <vector>
using namespace std;

class MyCircularDeque {
    int k;
    vector<int> items;  // front first

public:
    MyCircularDeque(int k) : k(k) {}

    bool insertFront(int value) {
        if (isFull()) return false;
        items.insert(items.begin(), value);  // every other item moves one place right
        return true;
    }

    bool insertLast(int value) {
        if (isFull()) return false;
        items.push_back(value);
        return true;
    }

    bool deleteFront() {
        if (isEmpty()) return false;
        items.erase(items.begin());  // every other item moves one place left
        return true;
    }

    bool deleteLast() {
        if (isEmpty()) return false;
        items.pop_back();
        return true;
    }

    int getFront() { return isEmpty() ? -1 : items.front(); }

    int getRear() { return isEmpty() ? -1 : items.back(); }

    bool isEmpty() { return items.empty(); }

    bool isFull() { return (int)items.size() == k; }
};
