#include <vector>
using namespace std;

class MyCircularDeque {
    int k;
    int head;  // slot of the front item
    int size;
    vector<int> slots;

public:
    MyCircularDeque(int k) : k(k), head(0), size(0), slots(k, 0) {}

    bool insertFront(int value) {
        if (isFull()) return false;
        int front = (head - 1 + k) % k;  // one slot back, wrapped before the start
        slots[front] = value;
        head = front;
        size++;
        return true;
    }

    bool insertLast(int value) {
        if (isFull()) return false;
        int slot = (head + size) % k;  // just after the last item, wrapped past the end
        slots[slot] = value;
        size++;
        return true;
    }

    bool deleteFront() {
        if (isEmpty()) return false;
        head = (head + 1) % k;
        size--;
        return true;
    }

    bool deleteLast() {
        if (isEmpty()) return false;
        size--;
        return true;
    }

    int getFront() { return isEmpty() ? -1 : slots[head]; }

    int getRear() {
        if (isEmpty()) return -1;
        int back = (head + size - 1) % k;
        return slots[back];
    }

    bool isEmpty() { return size == 0; }

    bool isFull() { return size == k; }
};
