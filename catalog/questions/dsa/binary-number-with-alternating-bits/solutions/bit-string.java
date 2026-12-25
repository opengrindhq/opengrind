class Solution {
    public boolean hasAlternatingBits(int n) {
        String text = Integer.toBinaryString(n);  // the bits of n, highest first
        for (int i = 1; i < text.length(); i++) {
            char left = text.charAt(i - 1);
            char right = text.charAt(i);
            boolean differs = left != right;
            if (!differs) return false;
        }
        return true;
    }
}
