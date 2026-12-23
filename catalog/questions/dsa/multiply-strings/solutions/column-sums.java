class Solution {
    private void addPairs(String num1, String num2, int[] totals) {
        int n = num1.length();
        int m = num2.length();
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                int a = num1.charAt(i) - '0';
                int b = num2.charAt(j) - '0';
                int product = a * b;
                // The last digits, i = n - 1 and j = m - 1, land in the last column, n + m - 1.
                int column = i + j + 1;
                totals[column] += product;
            }
        }
    }

    public String multiply(String num1, String num2) {
        int size = num1.length() + num2.length();
        int[] columns = new int[size];
        addPairs(num1, num2, columns);
        // Sweep right to left, carrying the tens of each column into the column on its left.
        for (int k = size - 1; k > 0; k--) {
            int total = columns[k];
            int carry = total / 10;
            columns[k] = total % 10;
            int left = k - 1;
            columns[left] += carry;
        }
        int start = 0;
        while (start < size - 1 && columns[start] == 0) {
            start++;
        }
        StringBuilder digits = new StringBuilder();
        for (int k = start; k < size; k++) {
            digits.append((char) ('0' + columns[k]));
        }
        return digits.toString();
    }
}
