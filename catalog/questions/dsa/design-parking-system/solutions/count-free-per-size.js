class ParkingSystem {
    constructor(big, medium, small) {
        this.free = [big, medium, small];
    }

    addCar(carType) {
        // Car types start at 1, so the count for a type is one place earlier in the list.
        const index = carType - 1;
        if (this.free[index] > 0) {
            this.free[index]--;
            return true;
        }
        return false;
    }
}
