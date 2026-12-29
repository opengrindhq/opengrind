class Solution {
    public int maxRemovalScore(String s) {
        int n = s.length();
        int full = 1 << n;
        int[] size = new int[full];
        boolean[] pal = new boolean[full];
        for (int mask = 1; mask < full; mask++) {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < n; i++)
                if (((mask >> i) & 1) == 1) sb.append(s.charAt(i));
            String chars = sb.toString();
            size[mask] = chars.length();
            pal[mask] = chars.equals(new StringBuilder(chars).reverse().toString());
        }
        int[] best = new int[full];
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask;  // the first letter still here: some piece has to take it
            int rest = mask ^ low;
            int result = 0;
            int sub = rest;
            while (true) {
                int piece = sub | low;
                int left = mask ^ piece;
                if (pal[piece]) {
                    int total = size[piece] * size[piece] + best[left];
                    result = Math.max(result, total);
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
            best[mask] = result;
        }
        return best[full - 1];
    }
}
