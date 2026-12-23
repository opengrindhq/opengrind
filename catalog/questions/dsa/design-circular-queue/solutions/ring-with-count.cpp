#include <vector>
using namespace std;

class MyCircularQueue {
public:
    MyCircularQueue(int k) : size(k), items(k, 0), head(0), count(0) {}

    bool enQueue(int value) {
        if (isFull()) return false;
        int slot = (head + count) % size; // the first free slot, wrapped past the end
        items[slot] = value;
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
        if (isEmpty()) return -1;
        int back = (head + count - 1) % size;
        return items[back];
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
