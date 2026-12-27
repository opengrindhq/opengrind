class Solution {
    public int maxDiff(int num) {
        String s = String.valueOf(num);
        String high = s, low = s;
        // Largest: the first digit that is not 9 becomes 9, everywhere it appears.
        for (int i = 0; i < s.length(); i++) {
            char up = s.charAt(i);
            if (up != '9') {
                high = s.replace(up, '9');
                break;
            }
        }
        // Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
        for (int j = 0; j < s.length(); j++) {
            char down = s.charAt(j);
            if (j == 0 && down != '1') {
                low = s.replace(down, '1');
                break;
            }
            if (down != '0' && down != '1') {
                low = s.replace(down, '0');
                break;
            }
        }
        int gap = Integer.parseInt(high) - Integer.parseInt(low);
        return gap;
    }
}
