class Solution {
    public int longestCommonPrefix(int[] arr1, int[] arr2) {
        int best = 0;
        for (int x : arr1) {
            for (int y : arr2) {
                String a = String.valueOf(x), b = String.valueOf(y);
                int length = 0;
                while (length < Math.min(a.length(), b.length()) && a.charAt(length) == b.charAt(length)) length++;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
