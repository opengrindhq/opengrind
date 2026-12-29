class Solution {
    public String nextPalindrome(String s) {
        int n = s.length();
        int m = n / 2;
        String middle = n % 2 == 1 ? s.substring(m, m + 1) : "";
        char[] left = s.substring(0, m).toCharArray();
        int last = m - 1;
        int tail = last;
        int i = tail - 1;
        while (i >= 0 && left[i] >= left[tail]) {
            tail = i;
            i--;
        }
        if (i < 0) return "";
        int j = last;
        while (left[j] <= left[i]) j--;
        char raised = left[j];
        left[j] = left[i];
        left[i] = raised;
        for (int a = tail, b = last; a < b; a++, b--) {
            char moved = left[a];
            left[a] = left[b];
            left[b] = moved;
        }
        String half = new String(left);
        return half + middle + new StringBuilder(half).reverse().toString();
    }
}
