import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Keeps one load in flight for each key, with the threads waiting for it in arrival order. */
class LoadCoordinator {
    private final CacheStore store;
    private final Map<String, Flight> flights = new HashMap<>();
    private final Object lock = new Object();

    LoadCoordinator(CacheStore store) {
        this.store = store;
    }

    String begin(String key, String thread, long now) {
        if (key.isEmpty() || thread.isEmpty()) {
            return "";
        }
        synchronized (lock) {
            if (!store.get(key, now).isEmpty()) {
                return "hit";
            }
            Flight flight = flights.get(key);
            if (flight == null) {
                flights.put(key, new Flight(thread));
                return "load";
            }
            if (flight.loader.equals(thread)) {
                return "load";
            }
            if (!flight.waiters.contains(thread)) {
                flight.waiters.add(thread);
            }
            return "wait";
        }
    }

    List<String> finish(String key, String thread, String value, long now) {
        synchronized (lock) {
            Flight flight = flights.get(key);
            if (flight == null || !flight.loader.equals(thread) || value.isEmpty()) {
                return new ArrayList<>();
            }
            store.put(key, value, now);
            flights.remove(key);
            return new ArrayList<>(flight.waiters);
        }
    }

    List<String> fail(String key, String thread) {
        synchronized (lock) {
            Flight flight = flights.get(key);
            if (flight == null || !flight.loader.equals(thread)) {
                return new ArrayList<>();
            }
            flights.remove(key);
            return new ArrayList<>(flight.waiters);
        }
    }

    List<String> waiting(String key) {
        synchronized (lock) {
            Flight flight = flights.get(key);
            return flight == null ? new ArrayList<>() : new ArrayList<>(flight.waiters);
        }
    }

    String loader(String key) {
        synchronized (lock) {
            Flight flight = flights.get(key);
            return flight == null ? "" : flight.loader;
        }
    }
}
