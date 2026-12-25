class ParkingSystem {
    int free[3];

public:
    ParkingSystem(int big, int medium, int small) {
        free[0] = big;
        free[1] = medium;
        free[2] = small;
    }

    bool addCar(int carType) {
        // Car types start at 1, so the count for a type is one place earlier in the list.
        int index = carType - 1;
        if (free[index] > 0) {
            free[index]--;
            return true;
        }
        return false;
    }
};
