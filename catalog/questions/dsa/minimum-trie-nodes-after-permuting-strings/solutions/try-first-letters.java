class Solution {
    private Map<List<String>, Integer> memo = new HashMap<>();

    private int best(List<String> state) {
        if (state.isEmpty()) return 0;
        if (memo.containsKey(state)) return memo.get(state);
        int n = state.size();
        List<List<Character>> choices = new ArrayList<>();
        for (String w : state) {
            TreeSet<Character> letters = new TreeSet<>();
            for (char ch : w.toCharArray()) letters.add(ch);
            choices.add(new ArrayList<>(letters));
        }
        int[] pick = new int[n];
        int result = Integer.MAX_VALUE;
        while (true) {
            TreeMap<Character, List<String>> groups = new TreeMap<>();
            for (int i = 0; i < n; i++) {
                char c = choices.get(i).get(pick[i]);
                StringBuilder rest = new StringBuilder(state.get(i));
                rest.deleteCharAt(rest.indexOf(String.valueOf(c)));
                List<String> members = groups.computeIfAbsent(c, key -> new ArrayList<>());
                if (rest.length() > 0) members.add(rest.toString());
            }
            int total = 0;
            for (List<String> members : groups.values()) {
                Collections.sort(members);
                total += 1 + best(members);
            }
            result = Math.min(result, total);
            int k = n - 1;
            while (k >= 0) {
                pick[k]++;
                if (pick[k] < choices.get(k).size()) break;
                pick[k] = 0;
                k--;
            }
            if (k < 0) break;
        }
        memo.put(state, result);
        return result;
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
