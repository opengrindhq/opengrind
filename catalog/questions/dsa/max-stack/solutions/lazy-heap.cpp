#include <queue>
#include <utility>
#include <vector>
using namespace std;

class MaxStack {
public:
    MaxStack() {}

    void push(int x) {
        int i = (int)values.size();
        values.push_back(x);
        gone.push_back(false);
        order.push_back(i);
        heap.push({x, i});  // largest value first; among equal values, the newer id
    }

    int pop() {
        trimTop();
        int i = order.back();
        order.pop_back();
        gone[i] = true;
        return values[i];
    }

    int top() {
        trimTop();
        return values[order.back()];
    }

    int peekMax() {
        trimHeap();
        return values[heap.top().second];
    }

    int popMax() {
        trimHeap();
        int i = heap.top().second;
        heap.pop();
        gone[i] = true;
        return values[i];
    }

private:
    vector<int> values;
    vector<bool> gone;
    vector<int> order;
    priority_queue<pair<int, int>> heap;

    void trimTop() {
        while (gone[order.back()]) order.pop_back();
    }

    void trimHeap() {
        while (gone[heap.top().second]) heap.pop();
    }
};
