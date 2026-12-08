#include <functional>
#include <queue>
#include <vector>
using namespace std;

class PhoneDirectory {
    // Numbers at or above `fresh` have never been handed out. `freed` holds released numbers, smallest first;
    // every one of them is below `fresh`.
    vector<bool> taken;
    int fresh = 0;
    priority_queue<int, vector<int>, greater<int>> freed;

public:
    PhoneDirectory(int maxNumbers) : taken(maxNumbers, false) {}

    int get() {
        int number;
        if (!freed.empty()) {
            number = freed.top();
            freed.pop();
        } else if (fresh < (int)taken.size()) {
            number = fresh++;
        } else {
            return -1;
        }
        taken[number] = true;
        return number;
    }

    bool check(int number) {
        return !taken[number];
    }

    void release(int number) {
        if (taken[number]) {
            taken[number] = false;
            freed.push(number);
        }
    }
};
