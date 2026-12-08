import java.util.ArrayList;
import java.util.List;

/** The compartments, in the order they are tried: smallest size first, then lowest number. */
class Pool {
    private final List<Compartment> compartments = new ArrayList<>();

    Pool(int small, int medium, int large) {
        addCompartments("small", "S", small);
        addCompartments("medium", "M", medium);
        addCompartments("large", "L", large);
    }

    private void addCompartments(String size, String letter, int count) {
        for (int number = 1; number <= count; number++) {
            compartments.add(new Compartment(letter + "-" + number, size));
        }
    }

    Compartment findFree(String parcelSize) {
        for (Compartment compartment : compartments) {
            if (compartment.isFree() && compartment.fits(parcelSize)) {
                return compartment;
            }
        }
        return null;
    }

    int freeCount(String size) {
        int free = 0;
        for (Compartment compartment : compartments) {
            if (compartment.size.equals(size) && compartment.isFree()) {
                free++;
            }
        }
        return free;
    }
}
