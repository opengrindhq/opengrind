class Solution {
    public int similarPairs(String[] words) {
        Map<Integer, Integer> seen = new HashMap<>();
        int pairs = 0;
        for (String w : words) {
            int mask = 0;
            for (char c : w.toCharArray()) {
                mask |= 1 << (c - 'a');
            }
            int before = seen.getOrDefault(mask, 0);
            pairs += before;
            seen.put(mask, before + 1);
        }
        return pairs;
    }
}
