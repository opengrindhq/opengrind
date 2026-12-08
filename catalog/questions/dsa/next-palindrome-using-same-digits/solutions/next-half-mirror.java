class Solution {
    public String nextPalindrome(String s) {
        int n = s.length();
        int m = n / 2;
        char[] left = s.substring(0, m).toCharArray();
        String mid = n % 2 == 1 ? s.substring(m, m + 1) : "";
        int i = left.length - 2;
        while (i >= 0 && left[i] >= left[i + 1]) i--;
        if (i < 0) return "";
        int j = left.length - 1;
        while (left[j] <= left[i]) j--;
        char t = left[i];
        left[i] = left[j];
        left[j] = t;
        for (int a = i + 1, b = left.length - 1; a < b; a++, b--) {
            char c = left[a];
            left[a] = left[b];
            left[b] = c;
        }
        String half = new String(left);
        return half + mid + new StringBuilder(half).reverse().toString();
    }
}
