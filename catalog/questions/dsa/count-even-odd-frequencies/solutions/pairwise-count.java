class Solution {
    public int[] countEvenOddFrequencies(int[] arr) {
        int odd = 0;
        int even = 0;
        HashSet<Integer> seen = new HashSet<>();
        for (int value : arr) {
            if (!seen.add(value)) continue; // counted already: each value counts once
            int tally = 0;
            for (int x : arr) {
                if (x == value) tally++;
            }
            if (tally % 2 == 1) odd++;
            else even++;
        }
        return new int[]{odd, even};
    }
}
