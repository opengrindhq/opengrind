class Solution {
    public int minSteps(String s, String t) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        for (char ch : t.toCharArray()) counts[ch - 'a']--;
        // Each letter's gap is closed one step at a time, whichever string the step goes into.
        int steps = 0;
        for (int c : counts) steps += Math.abs(c);
        return steps;
    }
}
