class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countDiPermutations(String s) {
        long answer = grow(s, new int[] {0});
        return (int) answer;
    }

    // How many full permutations grow out of this arrangement of the numbers 0 to placed - 1.
    private long grow(String s, int[] order) {
        int n = s.length();
        int placed = order.length;
        if (placed == n + 1) return 1;
        int last = order[placed - 1];
        char letter = s.charAt(placed - 1);
        // A rise ranks above the last number; a fall takes its rank or lower.
        int low = letter == 'I' ? last + 1 : 0;
        int high = letter == 'I' ? placed : last;
        long total = 0;
        for (int rank = low; rank <= high; rank++) {
            // Make room: every number at this rank or higher moves up by one.
            int[] grown = new int[placed + 1];
            for (int i = 0; i < placed; i++) grown[i] = order[i] >= rank ? order[i] + 1 : order[i];
            grown[placed] = rank;
            long found = grow(s, grown);
            long soFar = total + found;
            total = soFar;
        }
        return total % MOD;
    }
}
