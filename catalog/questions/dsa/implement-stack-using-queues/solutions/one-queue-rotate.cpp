#include <queue>

class MyStack {
    std::queue<int> queue;  // the newest value is at the front

public:
    MyStack() {}

    void push(int x) {
        queue.push(x);
        // Move the older values behind the new one, so the front is always the newest.
        for (size_t i = 1; i < queue.size(); i++) {
            queue.push(queue.front());
            queue.pop();
        }
    }

    int pop() {
        int value = queue.front();
        queue.pop();
        return value;
    }

    int top() {
        return queue.front();
    }

    bool empty() {
        return queue.empty();
    }
};
