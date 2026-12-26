class Solution {
    public List<String> rotateString(String text, int d) {
        int n = text.length();
        // A full turn of n moves changes nothing, so only the moves left over count.
        int k = d % n;
        List<String> out = new ArrayList<>();
        out.add(text.substring(k) + text.substring(0, k));
        // The last k letters start at n - k, so the right rotation cuts there.
        out.add(text.substring(n - k) + text.substring(0, n - k));
        return out;
    }
}
