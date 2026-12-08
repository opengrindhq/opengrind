class Solution {
    public long countOptions(int[] pants, int[] shirts, int[] shoes, int[] skirts, int budget) {
        int[] left = pairSums(pants, shirts);
        int[] right = pairSums(shoes, skirts);
        long total = 0;
        int j = right.length - 1;
        for (int l : left) {
            while (j >= 0 && l + right[j] > budget) j--;
            if (j < 0) break;
            total += j + 1;
        }
        return total;
    }

    private static int[] pairSums(int[] a, int[] b) {
        int[] sums = new int[a.length * b.length];
        int k = 0;
        for (int x : a)
            for (int y : b)
                sums[k++] = x + y;
        Arrays.sort(sums);
        return sums;
    }
}
