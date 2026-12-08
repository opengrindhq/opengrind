class Solution {
    public int[] coolSequence(int n) {
        if (n <= 2) return new int[]{-1};
        if (n == 3) return new int[]{2, 3, 25};
        List<Integer> pool = new ArrayList<>();
        for (int x = 4; x <= 60000; x++)
            if (x % 2 == 0 || x % 3 == 0) pool.add(x);
        int k = n - 2;
        List<Integer> chosen = new ArrayList<>(pool.subList(0, k));
        long total = 0;
        for (int x : chosen) total += x;
        int d = (int) (((1 - total) % 6 + 6) % 6);
        if (d != 0) {
            int[] byRes = new int[6];
            Arrays.fill(byRes, -1);
            for (int x : chosen)
                if (byRes[x % 6] < 0) byRes[x % 6] = x;
            for (int i = k; i < pool.size(); i++) {
                int y = pool.get(i);
                int need = (((y - d) % 6) + 6) % 6;
                if (byRes[need] >= 0) {
                    chosen.set(chosen.indexOf(byRes[need]), y);
                    break;
                }
            }
        }
        int[] ans = new int[k + 2];
        ans[0] = 2;
        ans[1] = 3;
        for (int i = 0; i < k; i++) ans[i + 2] = chosen.get(i);
        return ans;
    }
}
