import java.util.HashMap;

class WordFilter {
    private final HashMap<String, Integer> best = new HashMap<>();

    public WordFilter(String[] words) {
        for (int i = 0; i < words.length; i++) {
            String w = words[i];
            int n = w.length();
            for (int a = 1; a <= n; a++) {
                for (int b = 1; b <= n; b++) {
                    // Words come in index order, so the latest store for a key keeps the largest index.
                    best.put(w.substring(0, a) + "#" + w.substring(n - b), i);
                }
            }
        }
    }

    public int f(String pref, String suff) {
        return best.getOrDefault(pref + "#" + suff, -1);
    }
}
