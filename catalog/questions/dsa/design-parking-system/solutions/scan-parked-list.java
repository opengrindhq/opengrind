import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class ParkingSystem {
    private final int[] capacity;
    private final List<Integer> parked = new ArrayList<>();

    public ParkingSystem(int big, int medium, int small) {
        capacity = new int[] {big, medium, small};
    }

    public boolean addCar(int carType) {
        // Car types start at 1, so the spaces for a type are one place earlier in the list.
        int index = carType - 1;
        int limit = capacity[index];
        int taken = Collections.frequency(parked, carType);
        if (taken < limit) {
            parked.add(carType);
            return true;
        }
        return false;
    }
}
