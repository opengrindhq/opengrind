class Solution {
    public String smallestWord(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        int size = n + m - 1;
        char[] word = new char[size];
        Arrays.fill(word, 'a');
        boolean[] fixed = new boolean[size];
        for (int i = 0; i < n; i++) {
            if (str1.charAt(i) == 'T') {
                for (int j = 0; j < m; j++) {
                    int p = i + j;
                    if (fixed[p] && word[p] != str2.charAt(j)) return "";
                    word[p] = str2.charAt(j);
                    fixed[p] = true;
                }
            }
        }
        for (int i = 0; i < n; i++) {
            if (str1.charAt(i) == 'F' && new String(word, i, m).equals(str2)) {
                boolean done = false;
                for (int p = i + m - 1; p >= i; p--) {
                    if (!fixed[p]) {
                        word[p] = 'b';
                        fixed[p] = true;
                        done = true;
                        break;
                    }
                }
                if (!done) return "";
            }
        }
        return new String(word);
    }
}
