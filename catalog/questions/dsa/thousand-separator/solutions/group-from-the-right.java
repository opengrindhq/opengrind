class Solution {
    public String thousandSeparator(int n) {
        String s = Integer.toString(n);
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            // A dot goes before a digit when the digits from there to the end are a multiple of three, except at the front.
            if (i > 0 && (s.length() - i) % 3 == 0) {
                out.append('.');
            }
            out.append(s.charAt(i));
        }
        return out.toString();
    }
}
