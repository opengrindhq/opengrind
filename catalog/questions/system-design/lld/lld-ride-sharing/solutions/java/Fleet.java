import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Every driver by name, in the order they joined. */
class Fleet {
    private final Map<String, Driver> drivers = new LinkedHashMap<>();

    boolean add(String name, int x, int y) {
        if (name.isEmpty()) return false;
        Driver driver = drivers.get(name);
        if (driver == null) {
            drivers.put(name, new Driver(name, x, y));
            return true;
        }
        if (driver.online) return false;
        driver.online = true;
        driver.x = x;
        driver.y = y;
        return true;
    }

    boolean goOffline(String name) {
        Driver driver = drivers.get(name);
        if (driver == null || !driver.isFree()) return false;
        driver.online = false;
        return true;
    }

    boolean move(String name, int x, int y) {
        Driver driver = drivers.get(name);
        if (driver == null || !driver.online) return false;
        driver.moveTo(x, y);
        return true;
    }

    List<Driver> available() {
        List<Driver> free = new ArrayList<>();
        for (Driver driver : drivers.values()) {
            if (driver.isFree()) {
                free.add(driver);
            }
        }
        return free;
    }
}
