import java.util.List;

/** A group of approaches that go green together. */
class Phase {
    final List<String> approaches;

    Phase(List<String> approaches) {
        this.approaches = approaches;
    }

    boolean includes(String approach) {
        return approaches.contains(approach);
    }
}
