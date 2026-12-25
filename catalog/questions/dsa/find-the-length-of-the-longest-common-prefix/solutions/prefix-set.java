class Solution {
    public int longestCommonPrefix(int[] arr1, int[] arr2) {
        // Store the prefixes of each arr1 number, longest first.
        Set<Integer> prefixes = new HashSet<>();
        for (int x : arr1)
            for (int prefix = x; prefix > 0; prefix /= 10) prefixes.add(prefix);

        // Look up the prefixes of each arr2 number, longest first, while they can still beat best.
        int best = 0;
        for (int y : arr2) {
            int digits = String.valueOf(y).length();
            int prefix = y;
            for (int length = digits; length > best; length--) {
                if (prefixes.contains(prefix)) {
                    best = length;
                    break;
                }
                prefix /= 10;
            }
        }
        return best;
    }
}
