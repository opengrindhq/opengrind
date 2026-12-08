#include <deque>
#include <unordered_set>
using namespace std;

class OrderedQueue {
public:
    bool enqueue(int value) {
        if (members.count(value)) return false;
        members.insert(value);
        order.push_back(value);
        return true;
    }

    int dequeue() {
        if (order.empty()) return -1;
        int front = order.front();
        order.pop_front();
        members.erase(front);
        return front;
    }

    bool contains(int value) {
        return members.count(value) > 0;
    }

private:
    deque<int> order;
    unordered_set<int> members;
};
