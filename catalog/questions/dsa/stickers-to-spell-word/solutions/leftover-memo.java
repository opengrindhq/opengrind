class Solution {
    public int minStickers(String[] stickers, String target) {
        int[][] counts = new int[stickers.length][26];
        for (int i = 0; i < stickers.length; i++) {
            for (char ch : stickers[i].toCharArray()) counts[i][ch - 'a']++;
        }
        return fewest(target, counts, new HashMap<>());
    }

    private int fewest(String remaining, int[][] counts, Map<String, Integer> memo) {
        if (remaining.isEmpty()) return 0;
        Integer known = memo.get(remaining);
        if (known != null) return known;
        int best = -1;
        for (int[] c : counts) {
            if (c[remaining.charAt(0) - 'a'] == 0) continue;
            int[] need = new int[26];
            for (char ch : remaining.toCharArray()) need[ch - 'a']++;
            StringBuilder rest = new StringBuilder();
            for (int k = 0; k < 26; k++) {
                need[k] = Math.max(0, need[k] - c[k]);
                for (int t = 0; t < need[k]; t++) rest.append((char) ('a' + k));
            }
            int sub = fewest(rest.toString(), counts, memo);
            if (sub != -1 && (best == -1 || sub + 1 < best)) best = sub + 1;
        }
        memo.put(remaining, best);
        return best;
    }
}
