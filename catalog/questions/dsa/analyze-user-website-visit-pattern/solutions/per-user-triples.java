import java.util.*;

class Solution {
    public List<String> mostVisitedPattern(String[] username, String[] website, int[] timestamp) {
        // The timestamps are already in order, so each user's pages come out in time order.
        Map<String, List<String>> pagesByUser = new LinkedHashMap<>();
        for (int i = 0; i < username.length; i++) {
            pagesByUser.computeIfAbsent(username[i], k -> new ArrayList<>()).add(website[i]);
        }

        Map<List<String>, Integer> usersPerPattern = new HashMap<>();
        for (List<String> pages : pagesByUser.values()) {
            // A set, so a user counts once for a pattern, however many ways they match it.
            Set<List<String>> patterns = new HashSet<>();
            int m = pages.size();
            for (int a = 0; a < m - 2; a++)
                for (int b = a + 1; b < m - 1; b++)
                    for (int c = b + 1; c < m; c++) {
                        List<String> pick = Arrays.asList(pages.get(a), pages.get(b), pages.get(c));
                        patterns.add(pick);
                    }
            for (List<String> pattern : patterns) usersPerPattern.merge(pattern, 1, Integer::sum);
        }

        int best = 0;
        for (int count : usersPerPattern.values()) best = Math.max(best, count);
        List<String> chosen = null;
        for (Map.Entry<List<String>, Integer> entry : usersPerPattern.entrySet()) {
            List<String> pattern = entry.getKey();
            int count = entry.getValue();
            if (count == best && (chosen == null || compare(pattern, chosen) < 0)) chosen = pattern;
        }
        return new ArrayList<>(chosen);
    }

    // Page by page, which is dictionary order.
    private static int compare(List<String> a, List<String> b) {
        for (int i = 0; i < a.size(); i++) {
            int c = a.get(i).compareTo(b.get(i));
            if (c != 0) return c;
        }
        return 0;
    }
}
