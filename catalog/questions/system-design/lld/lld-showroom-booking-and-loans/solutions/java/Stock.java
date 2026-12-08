import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The cars the showroom has, in the order they were added. */
class Stock {
    private final Map<String, Vehicle> vehicles = new LinkedHashMap<>();

    boolean add(String vin, String model, long price) {
        if (vin.isEmpty() || model.isEmpty() || price <= 0 || vehicles.containsKey(vin)) return false;
        vehicles.put(vin, new Vehicle(vin, model, price));
        return true;
    }

    Vehicle find(String vin) {
        return vehicles.get(vin);
    }

    List<String> available() {
        List<String> free = new ArrayList<>();
        for (Vehicle vehicle : vehicles.values()) {
            if (!vehicle.held) free.add(vehicle.vin);
        }
        return free;
    }
}
