#include <algorithm>
#include <vector>
using namespace std;

class MinStack {
    vector<int> values;
    // mins[i] is the smallest of values[0..i].
    vector<int> mins;

public:
    MinStack() {}

    void push(int val) {
        int smallest = mins.empty() ? val : min(val, mins.back());
        values.push_back(val);
        mins.push_back(smallest);
    }

    void pop() {
        values.pop_back();
        mins.pop_back();
    }

    int top() {
        return values.back();
    }

    int getMin() {
        return mins.back();
    }
};
