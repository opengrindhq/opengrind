#include <functional>
#include <queue>
#include <vector>
using namespace std;

class SmallestInfiniteSet {
    int nextFree = 1;  // smallest number never taken out of the infinite set
    // Numbers put back and not yet taken out, smallest on top.
    priority_queue<int, vector<int>, greater<int>> back;
    vector<bool> inBack;  // the same numbers, for a quick duplicate check

public:
    SmallestInfiniteSet() : inBack(1001, false) {}

    int popSmallest() {
        if (!back.empty()) {
            int num = back.top();
            back.pop();
            inBack[num] = false;
            return num;
        }
        return nextFree++;
    }

    void addBack(int num) {
        if (num < nextFree && !inBack[num]) {
            back.push(num);
            inBack[num] = true;
        }
    }
};
