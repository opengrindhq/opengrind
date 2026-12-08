import java.util.List;

interface HashStrategy {
    /** The positions of an item, in order, each from 0 up to bits - 1. */
    List<Integer> positions(String item, int bits, int hashes);
}
