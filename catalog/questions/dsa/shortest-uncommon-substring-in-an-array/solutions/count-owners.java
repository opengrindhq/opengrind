class Solution {
    public List<String> shortestSubstrings(String[] arr) {
        // The distinct substrings of each string, and how many strings contain each one.
        List<Set<String>> subs = new ArrayList<>();
        Map<String, Integer> owners = new HashMap<>();
        for (String w : arr) {
            Set<String> set = new HashSet<>();
            for (int a = 0; a < w.length(); a++) {
                for (int b = a + 1; b <= w.length(); b++) {
                    set.add(w.substring(a, b));
                }
            }
            subs.add(set);
            for (String s : set) owners.merge(s, 1, Integer::sum);
        }
        List<String> answer = new ArrayList<>();
        for (Set<String> set : subs) {
            List<String> cand = new ArrayList<>(set);
            // Shortest first, then alphabetical: the first one held by a single string is the answer.
            cand.sort((x, y) -> x.length() != y.length() ? x.length() - y.length() : x.compareTo(y));
            String best = "";
            for (String s : cand) {
                if (owners.get(s) == 1) {
                    best = s;
                    break;
                }
            }
            answer.add(best);
        }
        return answer;
    }
}
