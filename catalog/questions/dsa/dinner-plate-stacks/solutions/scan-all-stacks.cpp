#include <vector>
using namespace std;

class DinnerPlates {
    int capacity;
    vector<vector<int>> stacks;

public:
    DinnerPlates(int capacity) : capacity(capacity) {}

    void push(int val) {
        for (int i = 0; i < (int)stacks.size(); i++) {
            if ((int)stacks[i].size() < capacity) {
                stacks[i].push_back(val);
                return;
            }
        }
        stacks.push_back({val});
    }

    int pop() {
        for (int i = (int)stacks.size() - 1; i >= 0; i--) {
            if (!stacks[i].empty()) return popAtStack(i);
        }
        return -1;
    }

    int popAtStack(int index) {
        if (index >= (int)stacks.size() || stacks[index].empty()) return -1;
        int value = stacks[index].back();
        stacks[index].pop_back();
        return value;
    }
};
