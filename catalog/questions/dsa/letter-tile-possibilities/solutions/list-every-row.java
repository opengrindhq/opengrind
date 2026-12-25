class Solution {
    public int numTilePossibilities(String tiles) {
        Set<String> rows = new HashSet<>();
        for (int k = 1; k <= tiles.length(); k++) {
            List<String> arrangements = new ArrayList<>();
            arrange(tiles, k, new boolean[tiles.length()], "", arrangements);
            rows.addAll(arrangements);  // the set drops the repeats
        }
        return rows.size();
    }

    // Every order of every k tiles, with equal letters still counted as separate tiles.
    private void arrange(String tiles, int k, boolean[] used, String picked, List<String> arrangements) {
        if (picked.length() == k) {
            arrangements.add(picked);
            return;
        }
        for (int i = 0; i < tiles.length(); i++) {
            if (used[i]) continue;
            used[i] = true;
            arrange(tiles, k, used, picked + tiles.charAt(i), arrangements);
            used[i] = false;
        }
    }
}
