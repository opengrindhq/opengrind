class Solution {
    public boolean substringInRotation(String s, String t) {
        int n = s.length(), m = t.length();
        for (int start = 0; start < n; start++) {
            // The rotation that begins at letter `start` of s.
            String front = s.substring(0, start);
            String rest = s.substring(start);
            String rotation = rest + front;
            String window = rotation.substring(0, Math.min(m, n));
            if (window.equals(t)) return true;
        }
        return false;
    }
}
