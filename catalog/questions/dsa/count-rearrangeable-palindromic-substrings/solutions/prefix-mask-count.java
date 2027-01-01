class Solution {
    public int countRearrangeable(String text) {
        Map<Integer, Integer> counts = new HashMap<>(); // how many times each set of odd letters came up
        counts.put(0, 1); // the empty start, before the first letter
        int mask = 0; // one bit per letter: 1 when its count so far is odd
        int total = 0;
        for (char ch : text.toCharArray()) {
            mask ^= 1 << (ch - 'a');
            int same = counts.getOrDefault(mask, 0); // starts that leave no odd letter
            int one_apart = 0; // starts that leave exactly one odd letter
            for (int bit = 0; bit < 26; bit++) {
                one_apart += counts.getOrDefault(mask ^ (1 << bit), 0);
            }
            total += same + one_apart;
            counts.put(mask, same + 1);
        }
        return total;
    }
}
