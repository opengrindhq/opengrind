class Solution {
    public int[] findEvenNumbers(int[] digits) {
        int n = digits.length;
        TreeSet<Integer> found = new TreeSet<>();  // drops repeats and stays in ascending order
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                for (int k = 0; k < n; k++) {
                    if (i == j || j == k || i == k) continue;  // one position can't fill two places
                    int number = 100 * digits[i] + 10 * digits[j] + digits[k];
                    if (number >= 100 && number % 2 == 0) found.add(number);
                }
            }
        }
        int[] out = new int[found.size()];
        int at = 0;
        for (int number : found) out[at++] = number;
        return out;
    }
}
