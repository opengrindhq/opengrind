class ParkingSystem {
    int free[3];

public:
    ParkingSystem(int big, int medium, int small) {
        free[0] = big;
        free[1] = medium;
        free[2] = small;
    }

    bool addCar(int carType) {
        // Car types start at 1, so the count for a type is one less than its number.
        if (free[carType - 1] > 0) {
            free[carType - 1]--;
            return true;
        }
        return false;
    }
};
