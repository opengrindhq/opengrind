class Solution {
    public int minimumPushes(String word) {
        int[] counts = new int[26];
        for (int i = 0; i < word.length(); i++) {
            counts[word.charAt(i) - 'a']++;
        }
        Arrays.sort(counts);  // ascending, so read the largest counts from the end
        int total = 0;
        for (int rank = 0; rank < 26; rank++) {
            int count = counts[25 - rank];
            // Eight keys, so the first eight letters cost one press, the next eight two, and so on.
            int presses = rank / 8 + 1;
            int cost = count * presses;
            total += cost;
        }
        return total;
    }
}
