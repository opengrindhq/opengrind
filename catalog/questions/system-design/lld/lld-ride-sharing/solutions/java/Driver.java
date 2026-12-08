/** One driver: where they are, whether they take trips, and the trip they are on. */
class Driver {
    final String name;
    long x;
    long y;
    boolean online = true;
    Trip trip = null;

    Driver(String name, long x, long y) {
        this.name = name;
        this.x = x;
        this.y = y;
    }

    boolean isFree() {
        return online && trip == null;
    }

    long distanceTo(long toX, long toY) {
        return Math.abs(x - toX) + Math.abs(y - toY);
    }

    void moveTo(long toX, long toY) {
        long steps = distanceTo(toX, toY);
        x = toX;
        y = toY;
        if (trip != null) {
            trip.recordMove(steps);
        }
    }
}
