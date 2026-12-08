class Solution {
    public String checkKnocks(int[] pattern, int[] knocks, int tolerance) {
        if (knocks.length != pattern.length + 1) return "deny";
        for (int i = 0; i < pattern.length; i++) {
            int gap = knocks[i + 1] - knocks[i];
            if (Math.abs(gap - pattern[i]) > tolerance) return "deny";
        }
        return "unlock";
    }
}
