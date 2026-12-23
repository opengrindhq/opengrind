#include <queue>
using namespace std;

class MyStack {
    queue<int> q1;  // holds every value, oldest at the front
    queue<int> q2;  // empty between calls; takes the older values out of the way

    void moveOlder() {
        // The last value left in q1 is the newest one.
        while (q1.size() > 1) {
            q2.push(q1.front());
            q1.pop();
        }
    }

public:
    MyStack() {}

    void push(int x) {
        q1.push(x);
    }

    int pop() {
        moveOlder();
        int value = q1.front();
        q1.pop();
        swap(q1, q2);
        return value;
    }

    int top() {
        moveOlder();
        int value = q1.front();
        // The newest value stays in the stack, so it goes behind the older ones again.
        q2.push(q1.front());
        q1.pop();
        swap(q1, q2);
        return value;
    }

    bool empty() {
        return q1.empty();
    }
};
