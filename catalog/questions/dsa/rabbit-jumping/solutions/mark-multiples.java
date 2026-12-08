class Solution {
    public int remainingCarrots(int n, int[] factors) {
        boolean[] eaten = new boolean[n + 1];
        Set<Integer> distinct = new HashSet<>();
        for (int a : factors) distinct.add(a);
        for (int a : distinct) {
            for (int m = a; m <= n; m += a) {
                eaten[m] = true;
            }
        }
        int left = 0;
        for (int x = 1; x <= n; x++) {
            if (!eaten[x]) left++;
        }
        return left;
    }
}
