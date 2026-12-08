import java.util.*;

class Solution {
    public List<String> mostVisitedPattern(String[] username, String[] website, int[] timestamp) {
        Map<String, List<String>> pagesByUser = new LinkedHashMap<>();
        for (int i = 0; i < username.length; i++) {
            pagesByUser.computeIfAbsent(username[i], k -> new ArrayList<>()).add(website[i]);
        }

        Map<List<String>, Integer> usersPerPattern = new HashMap<>();
        for (List<String> pages : pagesByUser.values()) {
            Set<List<String>> patterns = new HashSet<>();
            int m = pages.size();
            for (int a = 0; a < m; a++)
                for (int b = a + 1; b < m; b++)
                    for (int c = b + 1; c < m; c++)
                        patterns.add(Arrays.asList(pages.get(a), pages.get(b), pages.get(c)));
            for (List<String> p : patterns) usersPerPattern.merge(p, 1, Integer::sum);
        }

        int best = 0;
        for (int v : usersPerPattern.values()) best = Math.max(best, v);
        List<String> chosen = null;
        for (Map.Entry<List<String>, Integer> e : usersPerPattern.entrySet()) {
            if (e.getValue() != best) continue;
            if (chosen == null || compare(e.getKey(), chosen) < 0) chosen = e.getKey();
        }
        return new ArrayList<>(chosen);
    }

    private static int compare(List<String> a, List<String> b) {
        for (int i = 0; i < a.size(); i++) {
            int c = a.get(i).compareTo(b.get(i));
            if (c != 0) return c;
        }
        return 0;
    }
}
