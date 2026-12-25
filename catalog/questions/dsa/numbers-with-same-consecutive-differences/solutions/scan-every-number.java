class Solution {
    public List<Integer> numsSameConsecDiff(int n, int k) {
        List<Integer> found = new ArrayList<>();
        int first = 1;
        for (int i = 1; i < n; i++) first *= 10;
        // first * 10 fits in an int only up to n = 9, which is the largest n.
        for (int value = first; value < first * 10; value++) {
            String digits = String.valueOf(value);
            boolean fits = true;
            for (int i = 1; i < n && fits; i++) {
                fits = Math.abs(digits.charAt(i) - digits.charAt(i - 1)) == k;
            }
            if (fits) found.add(value);
        }
        return found;
    }
}
