#include <vector>
using namespace std;

class MyCircularQueue {
public:
    MyCircularQueue(int k) : size(k), items(k, 0), head(0), count(0) {}

    bool enQueue(int value) {
        if (isFull()) return false;
        items[(head + count) % size] = value;
        count++;
        return true;
    }

    bool deQueue() {
        if (isEmpty()) return false;
        head = (head + 1) % size;
        count--;
        return true;
    }

    int front() {
        return isEmpty() ? -1 : items[head];
    }

    int rear() {
        return isEmpty() ? -1 : items[(head + count - 1) % size];
    }

    bool isEmpty() {
        return count == 0;
    }

    bool isFull() {
        return count == size;
    }

private:
    int size;
    vector<int> items;
    int head;
    int count;
};
