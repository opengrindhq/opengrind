import java.util.List;

/** Spots come in the order they should be tried, so the first free one that fits is the answer. */
class SmallestFit implements SpotPicker {
    @Override
    public Spot pick(List<Spot> spots, String vehicleSize) {
        for (Spot spot : spots) {
            if (!spot.taken && spot.fits(vehicleSize)) {
                return spot;
            }
        }
        return null;
    }
}
