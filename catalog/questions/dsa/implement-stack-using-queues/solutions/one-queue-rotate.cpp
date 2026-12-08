#include <queue>
using namespace std;

class MyStack {
    queue<int> q;

public:
    void push(int x) {
        q.push(x);
        // Move the older values behind the new one, so the front is always the newest.
        for (size_t i = 1; i < q.size(); i++) {
            q.push(q.front());
            q.pop();
        }
    }

    int pop() {
        int value = q.front();
        q.pop();
        return value;
    }

    int top() {
        return q.front();
    }

    bool empty() {
        return q.empty();
    }
};
