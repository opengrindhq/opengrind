class Solution {
    public String multiply(String num1, String num2) {
        int n = num1.length();
        int m = num2.length();
        int[] cells = new int[n + m];
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                cells[i + j + 1] += (num1.charAt(i) - '0') * (num2.charAt(j) - '0');
            }
        }
        for (int k = n + m - 1; k > 0; k--) {
            cells[k - 1] += cells[k] / 10;
            cells[k] %= 10;
        }
        int start = 0;
        while (start < n + m - 1 && cells[start] == 0) {
            start++;
        }
        StringBuilder result = new StringBuilder();
        for (int k = start; k < n + m; k++) {
            result.append((char) ('0' + cells[k]));
        }
        return result.toString();
    }
}
