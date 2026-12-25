#include <vector>
using namespace std;

class PhoneDirectory {
    // One flag per number: true while it is taken.
    vector<bool> taken;

public:
    PhoneDirectory(int maxNumbers) : taken(maxNumbers, false) {}

    int get() {
        for (int number = 0; number < (int)taken.size(); number++) {
            if (!taken[number]) {
                taken[number] = true;
                return number;
            }
        }
        return -1;
    }

    bool check(int number) {
        return !taken[number];
    }

    void release(int number) {
        taken[number] = false;
    }
};
