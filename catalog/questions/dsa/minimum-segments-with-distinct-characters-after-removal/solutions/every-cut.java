class Solution {
    public int minSegments(String s) {
        int best = Integer.MAX_VALUE;
        for (char letter = 'a'; letter <= 'z'; letter++) {
            // A letter that isn't in s deletes nothing, so it never does better than one that is.
            if (s.indexOf(letter) < 0) continue;
            String t = s.replace(String.valueOf(letter), "");
            // plans.get(i): the first i letters of t, cut into the fewest segments
            List<List<String>> plans = new ArrayList<>();
            plans.add(new ArrayList<>());
            for (int i = 1; i <= t.length(); i++) {
                List<String> shortest = null;
                for (int j = 0; j < i; j++) {
                    // The last segment runs from j to i. Keep it only when its letters all differ.
                    String segment = t.substring(j, i);
                    if (segment.chars().distinct().count() != segment.length()) continue;
                    if (shortest == null || plans.get(j).size() + 1 < shortest.size()) {
                        shortest = new ArrayList<>(plans.get(j));
                        shortest.add(segment);
                    }
                }
                plans.add(shortest);
            }
            List<String> plan = plans.get(t.length());
            int count = plan.size();
            best = Math.min(best, count);
        }
        return best;
    }
}
