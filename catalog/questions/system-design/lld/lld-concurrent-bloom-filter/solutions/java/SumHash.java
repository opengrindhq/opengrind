import java.util.ArrayList;
import java.util.List;

/** The start is the total of the codes, and the step weighs each code by its place. */
class SumHash implements HashStrategy {
    @Override
    public List<Integer> positions(String item, int bits, int hashes) {
        long h1 = 0;
        long weighted = 0;
        for (int i = 0; i < item.length(); i++) {
            int c = item.charAt(i);
            h1 += c;
            weighted += (long) c * (i + 1);
        }
        long step = 1 + weighted;
        List<Integer> out = new ArrayList<>();
        for (int i = 0; i < hashes; i++) {
            out.add((int) ((h1 + i * step) % bits));
        }
        return out;
    }
}
