class Solution {
    private String letters;
    private int[] left;
    private int length;

    public String balancedRearrangement(String s, int k) {
        TreeSet<Character> distinct = new TreeSet<>();
        for (char c : s.toCharArray()) distinct.add(c);
        StringBuilder joined = new StringBuilder();
        for (char c : distinct) joined.append(c);
        letters = joined.toString();
        left = new int[letters.length()];
        for (char c : s.toCharArray()) left[letters.indexOf(c)]++;
        length = s.length();
        String found = place("", k);
        return found.isEmpty() ? "-1" : found;
    }

    private boolean isGood(String order, int k) {
        int[] counts = new int[letters.length()];
        for (int i = order.length() - 1; i >= 0; i--) {
            counts[letters.indexOf(order.charAt(i))]++;
            int hi = 0, lo = Integer.MAX_VALUE;
            for (int c : counts) {
                hi = Math.max(hi, c);
                lo = Math.min(lo, c);
            }
            int gap = hi - lo;
            if (gap > k) return false;
        }
        return true;
    }

    private String place(String order, int k) {
        if (order.length() == length) return isGood(order, k) ? order : "";
        for (int i = 0; i < letters.length(); i++) {
            if (left[i] > 0) {
                left[i]--;
                String found = place(order + letters.charAt(i), k);
                left[i]++;
                if (!found.isEmpty()) return found;
            }
        }
        return "";
    }
}
