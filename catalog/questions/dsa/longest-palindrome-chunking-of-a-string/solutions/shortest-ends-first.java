class Solution {
    public int longestDecomposition(String text) {
        int left = 0, right = text.length();  // the letters from left up to, not including, right are still uncut
        int size = 1;
        int count = 0;
        while (left < right) {
            if (size > (right - left) / 2) {
                count += 1;  // no two ends match, so what is left is one piece
                break;
            }
            String first = text.substring(left, left + size);
            String last = text.substring(right - size, right);
            if (first.equals(last)) {
                count += 2;
                left += size;
                right -= size;
                size = 1;
            } else {
                size += 1;
            }
        }
        return count;
    }
}
