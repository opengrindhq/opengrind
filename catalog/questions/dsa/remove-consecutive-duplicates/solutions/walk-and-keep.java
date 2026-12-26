class Solution {
    public String removeConsecutiveDuplicates(String s) {
        StringBuilder kept = new StringBuilder();
        walk(s, 0, kept);
        return kept.toString();
    }

    public void walk(String s, int i, StringBuilder kept) {
        if (i == s.length()) return;
        // A letter equal to the one right before it in the original string is a repeat, so it is skipped.
        if (i == 0 || s.charAt(i) != s.charAt(i - 1)) kept.append(s.charAt(i));
        walk(s, i + 1, kept);
    }
}
