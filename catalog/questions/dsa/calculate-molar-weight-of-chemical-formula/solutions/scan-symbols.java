class Solution {
    public int calculateWeight(String formula) {
        int total = 0;
        int i = 0, n = formula.length();
        while (i < n) {
            char c = formula.charAt(i);
            int weight = c == 'C' ? 12 : c == 'H' ? 1 : 16;
            i++;
            int count = 1;
            if (i < n && Character.isDigit(formula.charAt(i))) {
                count = formula.charAt(i) - '0';
                i++;
            }
            total += weight * count;
        }
        return total;
    }
}
