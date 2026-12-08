import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/** Turns songs and a seed into one fixed order, with no chance in it. */
class Shuffler {
    List<String> shuffle(List<String> songs, long seed) {
        List<String> out = new ArrayList<>(songs);
        long state = seed % 2147483648L;
        for (int i = out.size() - 1; i >= 1; i--) {
            state = (state * 1103515245L + 12345L) % 2147483648L;
            int j = (int) (state % (i + 1));
            Collections.swap(out, i, j);
        }
        return out;
    }
}
