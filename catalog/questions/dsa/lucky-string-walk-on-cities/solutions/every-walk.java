class Solution {
    private String[] codes;
    private String target;
    private List<List<Integer>> adj;
    private List<Integer> everyCity;
    private int k;
    private int[] walk;   // the city at each block
    private int[] count;  // the mismatches so far, after each block
    private int best;

    public int minMismatches(String[] codes, int[][] roads, String target) {
        this.codes = codes;
        this.target = target;
        int n = codes.length;
        k = target.length() / 3;
        adj = new ArrayList<>();
        everyCity = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
            everyCity.add(i);
        }
        for (int[] r : roads) {
            adj.get(r[0]).add(r[1]);
            adj.get(r[1]).add(r[0]);
        }
        walk = new int[k];
        count = new int[k];
        best = target.length(); // no walk can get more letters wrong than this
        extend(0);
        return best;
    }

    private void extend(int t) {
        if (t == k) {
            int total = count[k - 1];
            best = Math.min(best, total);
            return;
        }
        List<Integer> options = t > 0 ? adj.get(walk[t - 1]) : everyCity;
        int before = t > 0 ? count[t - 1] : 0;
        for (int city : options) {
            walk[t] = city;
            count[t] = before + cost(city, 3 * t);
            extend(t + 1);
        }
    }

    private int cost(int city, int start) {
        int c = 0;
        for (int i = 0; i < 3; i++) if (codes[city].charAt(i) != target.charAt(start + i)) c++;
        return c;
    }
}
