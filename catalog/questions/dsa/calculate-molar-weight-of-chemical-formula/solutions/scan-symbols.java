class Solution {
    public int calculateWeight(String formula) {
        int total = 0;
        int i = 0, n = formula.length();
        while (i < n) {
            char letter = formula.charAt(i);
            int weight = letter == 'C' ? 12 : letter == 'H' ? 1 : 16;
            i++;
            int count = 1;
            if (i < n && Character.isDigit(formula.charAt(i))) {
                count = formula.charAt(i) - '0';
                i++;
            }
            int added = weight * count;
            total += added;
        }
        return total;
    }
}
