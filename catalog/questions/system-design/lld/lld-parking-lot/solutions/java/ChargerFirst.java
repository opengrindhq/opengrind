import java.util.List;
import java.util.stream.Collectors;

/** Tries the spots with a charger, then leaves the choice to another picker. */
class ChargerFirst implements SpotPicker {
    private final SpotPicker otherwise;

    ChargerFirst(SpotPicker otherwise) {
        this.otherwise = otherwise;
    }

    @Override
    public Spot pick(List<Spot> spots, String vehicleSize) {
        List<Spot> withCharger = spots.stream().filter(s -> s.charger).collect(Collectors.toList());
        Spot spot = otherwise.pick(withCharger, vehicleSize);
        return spot != null ? spot : otherwise.pick(spots, vehicleSize);
    }
}
