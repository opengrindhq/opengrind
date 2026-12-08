class Solution {
    public int longestCommonPrefix(int[] arr1, int[] arr2) {
        // Every prefix of every number in arr1.
        Set<Integer> prefixes = new HashSet<>();
        for (int x : arr1)
            for (int v = x; v > 0; v /= 10) prefixes.add(v);

        int best = 0;
        for (int y : arr2) {
            int digits = String.valueOf(y).length();
            int v = y;
            for (int length = digits; length > best; length--) {
                if (prefixes.contains(v)) {
                    best = length;
                    break;
                }
                v /= 10;
            }
        }
        return best;
    }
}
