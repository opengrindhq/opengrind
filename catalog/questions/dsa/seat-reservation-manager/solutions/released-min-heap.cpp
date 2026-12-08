#include <functional>
#include <queue>
#include <vector>
using namespace std;

class SeatManager {
    int nextUntouched;
    // The seats given back, smallest on top.
    priority_queue<int, vector<int>, greater<int>> givenBack;

public:
    SeatManager(int n) : nextUntouched(1) {}

    int reserve() {
        if (!givenBack.empty()) {
            int seat = givenBack.top();
            givenBack.pop();
            return seat;
        }
        return nextUntouched++;
    }

    void unreserve(int seatNumber) {
        givenBack.push(seatNumber);
    }
};
