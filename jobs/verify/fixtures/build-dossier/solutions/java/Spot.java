import java.util.List;

class Spot {
    /** Smallest first. */
    static final List<String> SIZES = List.of("small", "medium", "large");

    final String name;
    final String size;
    boolean charger = false;
    boolean taken = false;

    Spot(String name, String size) {
        this.name = name;
        this.size = size;
    }

    boolean fits(String vehicleSize) {
        return SIZES.indexOf(size) >= SIZES.indexOf(vehicleSize);
    }
}
