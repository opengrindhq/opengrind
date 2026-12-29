class Solution {
    public int minSteps(String s, String t) {
        int[] counts = new int[26]; // one count for each letter, a to z
        for (char letter : s.toCharArray()) {
            int slot = letter - 'a';
            counts[slot]++; // s has one more of this letter
        }
        for (char letter : t.toCharArray()) {
            int slot = letter - 'a';
            counts[slot]--; // t has one to match it
        }
        return addGaps(counts);
    }

    private int addGaps(int[] counts) {
        int steps = 0;
        for (char letter = 'a'; letter <= 'z'; letter++) {
            int slot = letter - 'a';
            int count = counts[slot];
            if (count != 0) {
                int gap = Math.abs(count); // append this letter gap times to the string that has fewer
                steps += gap;
            }
        }
        return steps;
    }
}
