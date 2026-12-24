#include <algorithm>
#include <unordered_set>
using namespace std;

class SmallestInfiniteSet {
    int nextFree = 1;          // smallest number never taken out of the infinite set
    unordered_set<int> back;   // numbers put back and not yet taken out

public:
    SmallestInfiniteSet() {}

    int popSmallest() {
        if (!back.empty()) {
            int num = *min_element(back.begin(), back.end());
            back.erase(num);
            return num;
        }
        int num = nextFree;
        nextFree += 1;
        return num;
    }

    void addBack(int num) {
        // Numbers from nextFree up are still in the set, so putting them back does nothing.
        if (num < nextFree) {
            back.insert(num);
        }
    }
};
