class Solution {
    public String minInteger(String num, int k) {
        StringBuilder digits = new StringBuilder(num);
        int n = digits.length();
        for (int i = 0; i < n; i++) {
            // Any digit within k places ahead of position i can be brought to i.
            int end = (int) Math.min((long) n, (long) i + k + 1);
            int j = i;
            for (int t = i + 1; t < end; t++) {
                if (digits.charAt(t) < digits.charAt(j)) {
                    j = t;
                }
            }
            char smallest = digits.charAt(j);
            int cost = j - i;
            digits.deleteCharAt(j);
            digits.insert(i, smallest);
            k -= cost;
            if (k == 0) {
                break;
            }
        }
        return digits.toString();
    }
}
