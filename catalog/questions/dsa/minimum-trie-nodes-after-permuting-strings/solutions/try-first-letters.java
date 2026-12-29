class Solution {
    private Map<List<String>, Integer> memo = new HashMap<>();

    // The fewest nodes below one node. Each entry of state is the sorted letters
    // one word still has to place there.
    private int best(List<String> state) {
        if (memo.containsKey(state)) return memo.get(state);
        int n = state.size();
        List<List<Character>> choices = new ArrayList<>();
        for (String w : state) {
            TreeSet<Character> letters = new TreeSet<>();
            for (char ch : w.toCharArray()) letters.add(ch);
            choices.add(new ArrayList<>(letters));
        }
        int[] pick = new int[n];
        while (true) {
            TreeMap<Character, List<String>> groups = new TreeMap<>();
            for (int i = 0; i < n; i++) {
                char c = choices.get(i).get(pick[i]);
                StringBuilder left = new StringBuilder(state.get(i));
                left.deleteCharAt(left.indexOf(String.valueOf(c)));
                List<String> rest = groups.computeIfAbsent(c, key -> new ArrayList<>());
                if (left.length() > 0) rest.add(left.toString());
            }
            // One node for each group, and under it the best its leftovers can do.
            int total = 0;
            for (List<String> rest : groups.values()) {
                Collections.sort(rest);
                int below = rest.isEmpty() ? 0 : best(rest);
                total += 1 + below;
            }
            int kept = memo.getOrDefault(state, total);
            memo.put(state, Math.min(kept, total));
            int k = n - 1;
            while (k >= 0) {
                pick[k]++;
                if (pick[k] < choices.get(k).size()) break;
                pick[k] = 0;
                k--;
            }
            if (k < 0) break;
        }
        return memo.get(state);
    }

    public int minTrieNodes(String[] words) {
        List<String> state = new ArrayList<>();
        for (String w : words) {
            char[] cs = w.toCharArray();
            Arrays.sort(cs);
            state.add(new String(cs));
        }
        Collections.sort(state);
        return 1 + best(state);
    }
}
