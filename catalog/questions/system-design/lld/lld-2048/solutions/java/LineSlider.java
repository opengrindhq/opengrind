import java.util.ArrayList;
import java.util.List;

/** Slides one list of values toward its front and merges pairs, knowing nothing of the grid. */
class LineSlider {
    SlideResult slide(List<Integer> line, MergeRule rule) {
        List<Integer> out = new ArrayList<>();
        int gain = 0;
        boolean lastIsFresh = false;
        for (int value : line) {
            if (value == 0) {
                continue;
            }
            int last = out.size() - 1;
            if (last >= 0 && !lastIsFresh && rule.merges(out.get(last), value)) {
                int merged = rule.result(out.get(last), value);
                out.set(last, merged);
                gain += merged;
                lastIsFresh = true;
            } else {
                out.add(value);
                lastIsFresh = false;
            }
        }
        while (out.size() < line.size()) {
            out.add(0);
        }
        return new SlideResult(out, gain);
    }
}
