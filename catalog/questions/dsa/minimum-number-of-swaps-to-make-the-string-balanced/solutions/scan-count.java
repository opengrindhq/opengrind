class Solution {
    public int minSwaps(String s) {
        int depth = 0, unmatched = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '[') {
                depth++;
            } else if (depth > 0) {
                depth--;
            } else {
                unmatched++;
            }
        }
        // One swap can fix two unmatched closing brackets, so the answer is the count halved, rounded up.
        return (unmatched + 1) / 2;
    }
}
