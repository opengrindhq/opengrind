#include <functional>
#include <queue>
#include <unordered_set>
#include <vector>
using namespace std;

class SmallestInfiniteSet {
    int nextFree = 1;  // smallest number never taken out of the infinite set
    // Numbers put back and not yet taken out, smallest on top.
    priority_queue<int, vector<int>, greater<int>> back;
    unordered_set<int> inBack;  // the same numbers, for a quick duplicate check

public:
    SmallestInfiniteSet() {}

    int popSmallest() {
        if (!back.empty()) {
            int num = back.top();
            back.pop();
            inBack.erase(num);
            return num;
        }
        return nextFree++;
    }

    void addBack(int num) {
        if (num < nextFree && inBack.count(num) == 0) {
            back.push(num);
            inBack.insert(num);
        }
    }
};
