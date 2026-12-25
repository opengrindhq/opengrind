class ParkingSystem {
    constructor(big, medium, small) {
        this.capacity = [big, medium, small];
        this.parked = [];
    }

    addCar(carType) {
        // Car types start at 1, so the spaces for a type are one place earlier in the list.
        const index = carType - 1;
        const limit = this.capacity[index];
        const taken = this.parked.filter((parkedType) => parkedType === carType).length;
        if (taken < limit) {
            this.parked.push(carType);
            return true;
        }
        return false;
    }
}
