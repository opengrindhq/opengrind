#include <vector>
using namespace std;

class MyQueue {
    vector<int> items;  // the newest value is on top

    vector<int> flip() {
        // Moving everything out reverses it, so the oldest value ends on top of the helper.
        vector<int> helper;
        while (!items.empty()) {
            helper.push_back(items.back());
            items.pop_back();
        }
        return helper;
    }

public:
    MyQueue() {}

    void push(int x) {
        items.push_back(x);
    }

    int pop() {
        vector<int> helper = flip();
        int value = helper.back();
        helper.pop_back();
        while (!helper.empty()) {
            items.push_back(helper.back());
            helper.pop_back();
        }
        return value;
    }

    int peek() {
        vector<int> helper = flip();
        int value = helper.back();
        while (!helper.empty()) {
            items.push_back(helper.back());
            helper.pop_back();
        }
        return value;
    }

    bool empty() {
        return items.empty();
    }
};
