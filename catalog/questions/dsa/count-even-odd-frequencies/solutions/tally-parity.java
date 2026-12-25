class Solution {
    public int[] countEvenOddFrequencies(int[] arr) {
        HashMap<Integer, Integer> tallies = new HashMap<>();
        for (int value : arr) {
            int tally = tallies.getOrDefault(value, 0) + 1;
            tallies.put(value, tally);
        }
        int odd = 0;
        for (int tally : tallies.values()) {
            if (tally % 2 == 1) odd++;
        }
        return new int[]{odd, tallies.size() - odd}; // every tally that isn't odd is even
    }
}
