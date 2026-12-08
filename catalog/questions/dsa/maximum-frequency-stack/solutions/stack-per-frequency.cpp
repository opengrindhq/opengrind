#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class FreqStack {
    // How many times each value is in the stack now.
    unordered_map<int, int> count;
    // groups[f]: the values whose count reached f, newest last.
    unordered_map<int, vector<int>> groups;
    int maxCount;

public:
    FreqStack() : maxCount(0) {}

    void push(int val) {
        int f = ++count[val];
        groups[f].push_back(val);
        maxCount = max(maxCount, f);
    }

    int pop() {
        vector<int>& top = groups[maxCount];
        int val = top.back();
        top.pop_back();
        count[val]--;
        if (top.empty()) maxCount--;
        return val;
    }
};
