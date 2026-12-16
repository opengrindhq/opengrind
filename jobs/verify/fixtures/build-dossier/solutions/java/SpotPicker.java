import java.util.List;

interface SpotPicker {
    /** The spot to use, or null if none will do. */
    Spot pick(List<Spot> spots, String vehicleSize);
}
