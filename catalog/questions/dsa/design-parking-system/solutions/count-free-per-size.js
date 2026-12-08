class ParkingSystem {
    constructor(big, medium, small) {
        this.free = [big, medium, small];
    }

    addCar(carType) {
        // Car types start at 1, so the count for a type is one less than its number.
        if (this.free[carType - 1] > 0) {
            this.free[carType - 1]--;
            return true;
        }
        return false;
    }
}
