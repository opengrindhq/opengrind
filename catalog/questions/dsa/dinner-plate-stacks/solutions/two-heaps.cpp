#include <functional>
#include <queue>
#include <vector>
using namespace std;

class DinnerPlates {
    int capacity;
    vector<vector<int>> stacks;
    // Stacks that may have room: the smallest index comes out first.
    priority_queue<int, vector<int>, greater<int>> hasRoom;
    // Stacks that may hold plates: the largest index comes out first.
    priority_queue<int> hasPlates;

    int take(int i) {
        int value = stacks[i].back();
        stacks[i].pop_back();
        hasRoom.push(i);
        return value;
    }

public:
    DinnerPlates(int capacity) : capacity(capacity) {}

    void push(int val) {
        while (!hasRoom.empty() && (int)stacks[hasRoom.top()].size() == capacity)
            hasRoom.pop();
        if (hasRoom.empty()) {
            stacks.push_back({});
            hasRoom.push((int)stacks.size() - 1);
        }
        int i = hasRoom.top();
        stacks[i].push_back(val);
        hasPlates.push(i);
    }

    int pop() {
        while (!hasPlates.empty() && stacks[hasPlates.top()].empty())
            hasPlates.pop();
        if (hasPlates.empty()) return -1;
        return take(hasPlates.top());
    }

    int popAtStack(int index) {
        if (index >= (int)stacks.size() || stacks[index].empty()) return -1;
        return take(index);
    }
};
