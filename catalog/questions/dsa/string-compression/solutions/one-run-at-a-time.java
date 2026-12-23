class Solution {
    public char[] compress(char[] chars) {
        StringBuilder out = new StringBuilder();
        int start = 0;
        while (start < chars.length) {
            char ch = chars[start];
            int end = start;
            while (end < chars.length && chars[end] == ch) end++;
            int length = end - start;
            out.append(ch);
            if (length > 1) out.append(length);
            start = end;
        }
        return out.toString().toCharArray();
    }
}
