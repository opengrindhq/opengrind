class Solution {
    public long minimumSteps(String s) {
        long blacks = 0, steps = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') blacks++;
            else steps += blacks;
        }
        return steps;
    }
}
