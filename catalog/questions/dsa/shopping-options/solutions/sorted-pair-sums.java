class Solution {
    public long countOptions(int[] pants, int[] shirts, int[] shoes, int[] skirts, int budget) {
        int[] left = pairSums(pants, shirts);
        int[] right = pairSums(shoes, skirts);
        long ways = 0;
        int j = right.length - 1;
        for (int first : left) {
            int room = budget - first;
            // Later left sums leave no more room, so a right sum dropped here never fits again.
            while (j >= 0 && right[j] > room) j--;
            if (j < 0) break;
            // right[j] fits, and so does every sum before it.
            int fits = j + 1;
            ways += fits;
        }
        return ways;
    }

    private static int[] pairSums(int[] a, int[] b) {
        int[] sums = new int[a.length * b.length];
        int next = 0;
        for (int x : a)
            for (int y : b)
                sums[next++] = x + y;
        Arrays.sort(sums);
        return sums;
    }
}
