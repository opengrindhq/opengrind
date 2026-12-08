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
        values.push_back(val);
        mins.push_back(mins.empty() ? val : min(val, mins.back()));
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
