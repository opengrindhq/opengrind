#include <vector>
using namespace std;

class SeatManager {
    // One flag per seat, indexed by seat number.
    vector<bool> taken;

public:
    SeatManager(int n) : taken(n + 1, false) {}

    int reserve() {
        int seat = 1;
        while (taken[seat]) {
            seat++;
        }
        taken[seat] = true;
        return seat;
    }

    void unreserve(int seatNumber) {
        taken[seatNumber] = false;
    }
};
