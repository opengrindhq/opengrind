#include <vector>
using namespace std;

class MyQueue {
    // New values land in inbox. The oldest value is on top of outbox.
    vector<int> inbox;
    vector<int> outbox;

    void refill() {
        if (outbox.empty()) {
            while (!inbox.empty()) {
                outbox.push_back(inbox.back());
                inbox.pop_back();
            }
        }
    }

public:
    MyQueue() {}

    void push(int x) {
        inbox.push_back(x);
    }

    int pop() {
        refill();
        int value = outbox.back();
        outbox.pop_back();
        return value;
    }

    int peek() {
        refill();
        return outbox.back();
    }

    bool empty() {
        return inbox.empty() && outbox.empty();
    }
};
