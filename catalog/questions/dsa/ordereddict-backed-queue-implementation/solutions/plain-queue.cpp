#include <vector>
using namespace std;

class OrderedQueue {
public:
    bool enqueue(int value) {
        for (int i = head; i < (int)line.size(); i++) {
            int waiting = line[i];
            if (waiting == value) return false;
        }
        line.push_back(value);
        return true;
    }

    int dequeue() {
        if (head == (int)line.size()) return -1;
        int front = line[head];
        head++;
        return front;
    }

    bool contains(int value) {
        for (int i = head; i < (int)line.size(); i++) {
            int waiting = line[i];
            if (waiting == value) return true;
        }
        return false;
    }

private:
    vector<int> line;  // every value that joined, in arrival order
    int head = 0;      // the front of the queue; values before it have left
};
