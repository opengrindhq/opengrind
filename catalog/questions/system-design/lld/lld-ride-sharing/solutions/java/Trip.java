/** One trip and its life from match to drop-off. Each step checks the state it starts from. */
class Trip {
    static final String MATCHED = "matched";
    static final String ARRIVED = "arrived";
    static final String RIDING = "riding";
    static final String DONE = "done";
    static final String CANCELLED = "cancelled";

    final String id;
    final String rider;
    final Driver driver;
    String state = MATCHED;
    long arrivedAt = -1;
    long pickedUpAt = -1;
    long droppedOffAt = -1;
    long distance = -1;
    long fare = -1;

    Trip(String id, String rider, Driver driver) {
        this.id = id;
        this.rider = rider;
        this.driver = driver;
    }

    boolean arrive(long at) {
        if (!state.equals(MATCHED)) return false;
        state = ARRIVED;
        arrivedAt = at;
        return true;
    }

    boolean pickUp(long at) {
        if (!state.equals(MATCHED) && !state.equals(ARRIVED)) return false;
        state = RIDING;
        pickedUpAt = at;
        distance = 0;
        return true;
    }

    boolean dropOff(long at) {
        if (!state.equals(RIDING)) return false;
        state = DONE;
        droppedOffAt = at;
        return true;
    }

    boolean cancel() {
        if (!state.equals(MATCHED) && !state.equals(ARRIVED)) return false;
        state = CANCELLED;
        return true;
    }

    void recordMove(long steps) {
        if (state.equals(RIDING)) {
            distance += steps;
        }
    }
}
