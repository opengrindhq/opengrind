#include <algorithm>
#include <vector>
using namespace std;

class MaxStack {
public:
    MaxStack() {}

    void push(int x) {
        items.push_back(x);
    }

    int pop() {
        int x = items.back();
        items.pop_back();
        return x;
    }

    int top() {
        return items.back();
    }

    int peekMax() {
        return *max_element(items.begin(), items.end());
    }

    int popMax() {
        int best = *max_element(items.begin(), items.end());
        int at = (int)items.size() - 1;
        while (items[at] != best) at--;  // from the top down, so the copy nearest the top is found first
        items.erase(items.begin() + at);
        return best;
    }

private:
    vector<int> items;
};
