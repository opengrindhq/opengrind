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
        int leftmost = 0;
        while (!hasRoom.empty()) {
            leftmost = hasRoom.top();
            int filled = (int)stacks[leftmost].size();
            if (filled < capacity) break;
            hasRoom.pop();  // full now, so it has no room
        }
        if (hasRoom.empty()) {
            leftmost = (int)stacks.size();
            stacks.push_back({});
            hasRoom.push(leftmost);
        }
        stacks[leftmost].push_back(val);
        hasPlates.push(leftmost);
    }

    int pop() {
        while (!hasPlates.empty()) {
            int rightmost = hasPlates.top();
            int plates = (int)stacks[rightmost].size();
            if (plates > 0) return take(rightmost);
            hasPlates.pop();  // empty now, so it has no plates
        }
        return -1;
    }

    int popAtStack(int index) {
        if (index >= (int)stacks.size() || stacks[index].empty()) return -1;
        return take(index);
    }
};
