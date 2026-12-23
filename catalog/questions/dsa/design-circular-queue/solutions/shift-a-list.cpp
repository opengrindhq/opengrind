#include <vector>
using namespace std;

class MyCircularQueue {
public:
    MyCircularQueue(int k) : size(k) {}

    bool enQueue(int value) {
        if (isFull()) return false;
        items.push_back(value);
        return true;
    }

    bool deQueue() {
        if (isEmpty()) return false;
        items.erase(items.begin()); // every other item moves one place left
        return true;
    }

    int front() {
        return isEmpty() ? -1 : items.front();
    }

    int rear() {
        return isEmpty() ? -1 : items.back();
    }

    bool isEmpty() {
        return items.empty();
    }

    bool isFull() {
        return (int)items.size() == size;
    }

private:
    int size;
    vector<int> items;
};
