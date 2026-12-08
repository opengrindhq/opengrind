class Solution {
    public String balancedRearrangement(String s, int k) {
        TreeSet<Character> distinct = new TreeSet<>();
        for (char c : s.toCharArray()) distinct.add(c);
        int n = distinct.size();
        char[] letters = new char[n];
        int[] start = new int[n];
        int idx = 0;
        for (char c : distinct) {
            letters[idx] = c;
            int count = 0;
            for (char x : s.toCharArray()) if (x == c) count++;
            start[idx] = count;
            idx++;
        }
        Map<String, Boolean> memo = new HashMap<>();
        if (!feasible(start, k, memo)) return "-1";
        StringBuilder out = new StringBuilder();
        int[] state = start.clone();
        for (int step = 0; step < s.length(); step++) {
            for (int i = 0; i < n; i++) {
                if (state[i] > 0) {
                    state[i]--;
                    if (feasible(state, k, memo)) {
                        out.append(letters[i]);
                        break;
                    }
                    state[i]++;
                }
            }
        }
        return out.toString();
    }

    private boolean feasible(int[] state, int k, Map<String, Boolean> memo) {
        String key = Arrays.toString(state);
        Boolean known = memo.get(key);
        if (known != null) return known;
        int hi = Integer.MIN_VALUE, lo = Integer.MAX_VALUE;
        for (int c : state) {
            hi = Math.max(hi, c);
            lo = Math.min(lo, c);
        }
        boolean ok = false;
        if (hi - lo > k) {
            ok = false;
        } else if (hi == 0) {
            ok = true;
        } else {
            for (int i = 0; i < state.length && !ok; i++) {
                if (state[i] > 0) {
                    state[i]--;
                    ok = feasible(state, k, memo);
                    state[i]++;
                }
            }
        }
        memo.put(key, ok);
        return ok;
    }
}
