import java.util.HashMap;

class WordFilter {
    private final HashMap<String, Integer> best = new HashMap<>();

    public WordFilter(String[] words) {
        for (int i = 0; i < words.length; i++) {
            String w = words[i];
            int n = w.length();
            for (int a = 1; a <= n; a++) {
                String prefix = w.substring(0, a);
                for (int b = 1; b <= n; b++) {
                    String suffix = w.substring(n - b);
                    // Words come in index order, so the latest store for a key keeps the largest index.
                    best.put(prefix + "#" + suffix, i);
                }
            }
        }
    }

    public int f(String pref, String suff) {
        return best.getOrDefault(pref + "#" + suff, -1);
    }
}
