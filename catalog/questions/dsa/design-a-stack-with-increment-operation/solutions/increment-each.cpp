#include <algorithm>
#include <vector>
using namespace std;

class CustomStack {
    int maxSize;
    vector<int> items;

public:
    CustomStack(int maxSize) : maxSize(maxSize) {}

    void push(int x) {
        if ((int)items.size() < maxSize) items.push_back(x);
    }

    int pop() {
        if (items.empty()) return -1;
        int value = items.back();
        items.pop_back();
        return value;
    }

    void increment(int k, int val) {
        int count = min(k, (int)items.size());  // a short stack has fewer than k items
        for (int i = 0; i < count; i++) items[i] += val;
    }
};
