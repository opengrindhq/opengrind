class Solution {
    public int[] sumSmallerEarlier(int[] resistance) {
        final long MOD = 1_000_000_007L;
        int[] result = new int[resistance.length];
        for (int i = 0; i < resistance.length; i++) {
            int x = resistance[i];
            long total = 0;
            for (int j = 0; j < i; j++) {
                if (resistance[j] < x) total += resistance[j];
            }
            result[i] = (int) (total % MOD);
        }
        return result;
    }
}
