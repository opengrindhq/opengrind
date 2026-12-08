import java.util.ArrayList;
import java.util.List;

/** One load in progress: who is loading, and who waits. */
class Flight {
    final String loader;
    final List<String> waiters = new ArrayList<>();

    Flight(String loader) {
        this.loader = loader;
    }
}
