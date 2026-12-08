import java.util.List;

/** The nearest free driver along the grid, and on a tie the name that comes first. */
class NearestDriver implements Matcher {
    @Override
    public Driver pick(List<Driver> free, long x, long y) {
        Driver best = null;
        long bestDistance = 0;
        for (Driver driver : free) {
            long distance = driver.distanceTo(x, y);
            if (best == null || distance < bestDistance || (distance == bestDistance && driver.name.compareTo(best.name) < 0)) {
                best = driver;
                bestDistance = distance;
            }
        }
        return best;
    }
}
