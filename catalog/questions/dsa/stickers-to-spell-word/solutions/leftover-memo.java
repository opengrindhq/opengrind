class Solution {
    private int[][] counts;
    // Letters missing -> fewest stickers, or -1 if they can't be covered.
    private Map<String, Integer> memo;

    public int minStickers(String[] stickers, String target) {
        counts = new int[stickers.length][26];
        for (int i = 0; i < stickers.length; i++) {
            for (char ch : stickers[i].toCharArray()) counts[i][ch - 'a']++;
        }
        memo = new HashMap<>();
        return fewest(target);
    }

    // The letters still missing after one sticker, in sorted order.
    private String cut(String letters, int[] have) {
        int[] need = new int[26];
        for (char ch : letters.toCharArray()) need[ch - 'a']++;
        StringBuilder rest = new StringBuilder();
        for (int k = 0; k < 26; k++) {
            for (int copy = have[k]; copy < need[k]; copy++) rest.append((char) ('a' + k));
        }
        return rest.toString();
    }

    private int fewest(String remaining) {
        if (remaining.isEmpty()) return 0;
        Integer known = memo.get(remaining);
        if (known != null) return known;
        char first = remaining.charAt(0);
        int best = -1;
        // Some sticker in any answer supplies the first missing letter, so only those need trying.
        for (int[] have : counts) {
            if (have[first - 'a'] == 0) continue;
            String rest = cut(remaining, have);
            int after = fewest(rest); // stickers still needed after this one
            if (after != -1) {
                int count = after + 1;
                if (best == -1 || count < best) best = count;
            }
        }
        memo.put(remaining, best);
        return best;
    }
}
