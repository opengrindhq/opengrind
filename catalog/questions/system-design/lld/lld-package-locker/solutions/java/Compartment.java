import java.util.List;

class Compartment {
    /** Smallest first. */
    static final List<String> SIZES = List.of("small", "medium", "large");

    final String name;
    final String size;
    Ticket ticket = null;

    Compartment(String name, String size) {
        this.name = name;
        this.size = size;
    }

    boolean isFree() {
        return ticket == null;
    }

    boolean fits(String parcelSize) {
        return SIZES.indexOf(size) >= SIZES.indexOf(parcelSize);
    }
}
