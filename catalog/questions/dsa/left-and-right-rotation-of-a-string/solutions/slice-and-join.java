class Solution {
    public List<String> rotateString(String text, int d) {
        int n = text.length();
        int k = d % n;
        List<String> out = new ArrayList<>();
        out.add(text.substring(k) + text.substring(0, k));
        out.add(text.substring(n - k) + text.substring(0, n - k));
        return out;
    }
}
