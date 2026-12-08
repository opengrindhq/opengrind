class Solution {
    public int minOperations(String s1, String s2, int x) {
        int n = s1.length();
        int[] diffs = new int[n];
        int k = 0;
        for (int i = 0; i < n; i++) {
            if (s1.charAt(i) != s2.charAt(i)) diffs[k++] = i;
        }
        if (k % 2 == 1) return -1;
        int[] saving = new int[k + 1];
        for (int j = 2; j <= k; j++) {
            int gain = x - (diffs[j - 1] - diffs[j - 2]);
            saving[j] = Math.max(saving[j - 1], saving[j - 2] + Math.max(0, gain));
        }
        return (k / 2) * x - saving[k];
    }
}
