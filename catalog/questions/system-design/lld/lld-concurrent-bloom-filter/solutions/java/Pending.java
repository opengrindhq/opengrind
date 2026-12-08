import java.util.Map;

class Pending {
    /** Word number to the bits the item needs in it. */
    final Map<Integer, Integer> masks;
    /** Word number to the word's value when the add began. */
    final Map<Integer, Integer> seen;

    Pending(Map<Integer, Integer> masks, Map<Integer, Integer> seen) {
        this.masks = masks;
        this.seen = seen;
    }
}
