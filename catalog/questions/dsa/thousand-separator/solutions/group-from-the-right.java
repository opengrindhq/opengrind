class Solution {
    public String thousandSeparator(int n) {
        String s = Integer.toString(n);
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            int remaining = s.length() - i;  // the digits from this one to the end
            int over = remaining % 3;  // what is left when groups of three are taken from the end
            // After the first digit, a group starts here when none are over. The first digit needs no dot in front.
            if (i > 0 && over == 0) {
                out.append('.');
            }
            out.append(s.charAt(i));
        }
        return out.toString();
    }
}
