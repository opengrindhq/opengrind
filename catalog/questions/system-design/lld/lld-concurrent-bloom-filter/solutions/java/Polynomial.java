import java.util.ArrayList;
import java.util.List;

/** Two running sums over the character codes give a start and a step. */
class Polynomial implements HashStrategy {
    @Override
    public List<Integer> positions(String item, int bits, int hashes) {
        long h1 = 0;
        long h2 = 0;
        for (int i = 0; i < item.length(); i++) {
            int c = item.charAt(i);
            h1 = (h1 * 31 + c) % 1000000007L;
            h2 = (h2 * 131 + c) % 998244353L;
        }
        long step = h2 + 1;
        List<Integer> out = new ArrayList<>();
        for (int i = 0; i < hashes; i++) {
            out.add((int) ((h1 + i * step) % bits));
        }
        return out;
    }
}
