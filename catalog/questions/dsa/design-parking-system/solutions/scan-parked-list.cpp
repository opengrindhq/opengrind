#include <algorithm>
#include <vector>
using namespace std;

class ParkingSystem {
    vector<int> capacity;
    vector<int> parked;

public:
    ParkingSystem(int big, int medium, int small) : capacity{big, medium, small} {}

    bool addCar(int carType) {
        // Car types start at 1, so the spaces for a type are one place earlier in the list.
        int index = carType - 1;
        int limit = capacity[index];
        int taken = count(parked.begin(), parked.end(), carType);
        if (taken < limit) {
            parked.push_back(carType);
            return true;
        }
        return false;
    }
};
