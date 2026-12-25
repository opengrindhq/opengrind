#include <algorithm>
#include <vector>
using namespace std;

class CustomStack {
    int maxSize;
    // items[i] is the value at position i. extra[i] is owed to position i and to every position below it.
    vector<int> items, extra;

public:
    CustomStack(int maxSize) : maxSize(maxSize) {}

    void push(int x) {
        if ((int)items.size() < maxSize) {
            items.push_back(x);
            extra.push_back(0);
        }
    }

    int pop() {
        if (items.empty()) return -1;
        int amount = extra.back();
        int value = items.back() + amount;
        items.pop_back();
        extra.pop_back();
        if (!extra.empty()) extra.back() += amount;  // the items below are still owed it
        return value;
    }

    void increment(int k, int val) {
        if (items.empty()) return;
        int spot = min(k, (int)items.size()) - 1;  // the highest item this increment reaches
        extra[spot] += val;
    }
};
