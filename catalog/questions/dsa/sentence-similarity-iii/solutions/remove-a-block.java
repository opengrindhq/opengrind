import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public boolean areSentencesSimilar(String sentence1, String sentence2) {
        List<String> a = Arrays.asList(sentence1.split(" "));
        List<String> b = Arrays.asList(sentence2.split(" "));
        if (a.size() > b.size()) {
            List<String> swap = a;
            a = b;
            b = swap;
        }
        // b is the longer list. Cutting one run of words out of it must leave a.
        int n = b.size();
        for (int i = 0; i <= n; i++) {
            for (int j = i; j <= n; j++) {
                List<String> kept = new ArrayList<>(b.subList(0, i));
                kept.addAll(b.subList(j, n));
                if (kept.equals(a)) return true;
            }
        }
        return false;
    }
}
