class Solution {
    public char[] compress(char[] chars) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < chars.length) {
            int j = i;
            while (j < chars.length && chars[j] == chars[i]) j++;
            out.append(chars[i]);
            if (j - i > 1) out.append(j - i);
            i = j;
        }
        return out.toString().toCharArray();
    }
}
