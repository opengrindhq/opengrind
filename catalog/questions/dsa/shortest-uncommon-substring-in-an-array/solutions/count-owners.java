class Solution {
    public List<String> shortestSubstrings(String[] arr) {
        // The distinct substrings of each string, and how many strings contain each one.
        List<Set<String>> subs = new ArrayList<>();
        Map<String, Integer> owners = new HashMap<>();
        for (String w : arr) {
            Set<String> held = new HashSet<>();
            for (int a = 0; a < w.length(); a++) {
                for (int b = a + 1; b <= w.length(); b++) {
                    held.add(w.substring(a, b));
                }
            }
            subs.add(held);
            for (String sub : held) owners.merge(sub, 1, Integer::sum);
        }
        List<String> answer = new ArrayList<>();
        for (Set<String> mine : subs) {
            List<String> cand = new ArrayList<>(mine);
            // Shortest first, then alphabetical: the first one held by a single string is the answer.
            cand.sort((x, y) -> x.length() != y.length() ? x.length() - y.length() : x.compareTo(y));
            String best = "";
            for (String sub : cand) {
                int count = owners.get(sub);
                if (count == 1) {
                    best = sub;
                    break;
                }
            }
            answer.add(best);
        }
        return answer;
    }
}
