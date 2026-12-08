class Solution {
    public int minSteps(String s, String t) {
        int[] need = new int[26];
        for (char ch : s.toCharArray()) need[ch - 'a']++;
        for (char ch : t.toCharArray()) need[ch - 'a']--;
        int steps = 0;
        for (int x : need) {
            if (x > 0) steps += x;
        }
        return steps;
    }
}
