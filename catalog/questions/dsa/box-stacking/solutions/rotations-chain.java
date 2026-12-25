class Solution {
    public int tallestStack(int[] height, int[] width, int[] length) {
        List<int[]> items = new ArrayList<>();
        for (int i = 0; i < height.length; i++) {
            int[] d = {height[i], width[i], length[i]};
            Arrays.sort(d);
            items.add(new int[]{d[0], d[1], d[2]});
            items.add(new int[]{d[0], d[2], d[1]});
            items.add(new int[]{d[1], d[2], d[0]});
        }
        items.sort((x, y) -> x[0] != y[0] ? y[0] - x[0] : y[1] - x[1]);
        int m = items.size();
        long[] best = new long[m];
        long ans = 0;
        for (int i = 0; i < m; i++) {
            long under = 0;
            for (int j = 0; j < i; j++) {
                int[] a = items.get(j);
                int[] b = items.get(i);
                if (a[0] > b[0] && a[1] > b[1]) {
                    under = Math.max(under, best[j]);
                }
            }
            best[i] = under + items.get(i)[2];
            ans = Math.max(ans, best[i]);
        }
        return (int) ans;
    }
}
