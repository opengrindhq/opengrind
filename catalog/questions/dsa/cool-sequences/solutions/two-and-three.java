class Solution {
    public int[] coolSequence(int n) {
        if (n <= 2) return new int[]{-1};
        if (n == 3) return new int[]{2, 3, 25};
        List<Integer> picks = new ArrayList<>(List.of(2, 3));
        long total = 5;
        int x = 4;
        while (picks.size() < n && x <= 60000) {
            if (x % 2 == 0 || x % 3 == 0) {
                picks.add(x);
                total += x;
            }
            x++;
        }
        int over = (int) (total % 6);
        if (over != 0) {
            // left[r] is the first pick after 2 and 3 that leaves r when divided by 6, or 0.
            int[] left = new int[6];
            for (int i = 2; i < picks.size(); i++) {
                int p = picks.get(i);
                if (left[p % 6] == 0) left[p % 6] = p;
            }
            for (int spare = x; spare <= 60000; spare++) {
                if (spare % 2 == 0 || spare % 3 == 0) {
                    long grown = total + spare;
                    int need = (int) (grown % 6);
                    int old = left[need];
                    if (old > 0) {
                        picks.set(picks.indexOf(old), spare);
                        total = grown - old;
                        break;
                    }
                }
            }
        }
        int[] ans = new int[picks.size()];
        for (int i = 0; i < ans.length; i++) ans[i] = picks.get(i);
        return ans;
    }
}
