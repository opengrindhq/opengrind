class Solution {
    public int[] countEvenOddFrequencies(int[] arr) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        for (int v : arr) counts.merge(v, 1, Integer::sum);
        int odd = 0;
        for (int c : counts.values()) {
            if (c % 2 == 1) odd++;
        }
        return new int[]{odd, counts.size() - odd};
    }
}
