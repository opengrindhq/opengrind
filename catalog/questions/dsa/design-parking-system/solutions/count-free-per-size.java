class ParkingSystem {
    private final int[] free;

    public ParkingSystem(int big, int medium, int small) {
        free = new int[] {big, medium, small};
    }

    public boolean addCar(int carType) {
        // Car types start at 1, so the count for a type is one less than its number.
        if (free[carType - 1] > 0) {
            free[carType - 1]--;
            return true;
        }
        return false;
    }
}
