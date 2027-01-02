class Solution {
    public String checkKnocks(int[] pattern, int[] knocks, int tolerance) {
        if (knocks.length != pattern.length + 1) return "deny";
        for (int i = 0; i < pattern.length; i++) {
            int gap = knocks[i + 1] - knocks[i];
            int off = Math.abs(gap - pattern[i]);
            if (off > tolerance) return "deny";
        }
        return "unlock";
    }
}
