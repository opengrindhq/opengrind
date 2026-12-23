class Solution {
    public int minSteps(String s, String t) {
        int[] need = new int[26]; // one count for each letter, a to z
        for (int i = 0; i < s.length(); i++) {
            int slot = s.charAt(i) - 'a';
            need[slot]++; // s needs one more of this letter
        }
        for (int i = 0; i < t.length(); i++) {
            int slot = t.charAt(i) - 'a';
            need[slot]--; // t brings one of this letter
        }
        int steps = 0;
        for (int count : need) {
            if (count > 0) steps += count; // t is short of this many
        }
        return steps;
    }
}
