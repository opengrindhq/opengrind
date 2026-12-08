class Solution {
    public int countRearrangeable(String text) {
        Map<Integer, Integer> counts = new HashMap<>();
        counts.put(0, 1);
        int mask = 0;
        long total = 0;
        for (char ch : text.toCharArray()) {
            mask ^= 1 << (ch - 'a');
            total += counts.getOrDefault(mask, 0);
            for (int bit = 0; bit < 26; bit++) {
                total += counts.getOrDefault(mask ^ (1 << bit), 0);
            }
            counts.merge(mask, 1, Integer::sum);
        }
        return (int) total;
    }
}
