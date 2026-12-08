import java.util.List;

/** One room, which knows its own state and changes it only through a few small moves. */
class Room {
    static final List<String> TYPES = List.of("single", "double", "suite");
    static final String FREE = "free";
    static final String OCCUPIED = "occupied";
    static final String DIRTY = "dirty";

    final String number;
    final String kind;
    String status = FREE;

    Room(String number, String kind) {
        this.number = number;
        this.kind = kind;
    }

    boolean ready() {
        return FREE.equals(status);
    }

    void occupy() {
        status = OCCUPIED;
    }

    void vacate() {
        status = DIRTY;
    }

    boolean clean() {
        if (!DIRTY.equals(status)) {
            return false;
        }
        status = FREE;
        return true;
    }
}
