class Solution {
    public String sortLetters(String s) {
        char[] up = sortedRange(s, 'A', 'Z');
        char[] low = sortedRange(s, 'a', 'z');
        char[] letters = new char[up.length + low.length];
        System.arraycopy(up, 0, letters, 0, up.length);
        System.arraycopy(low, 0, letters, up.length, low.length);
        char[] chars = s.toCharArray();
        int k = 0;
        for (int i = 0; i < chars.length; i++) {
            char c = chars[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) chars[i] = letters[k++];
        }
        return new String(chars);
    }

    private char[] sortedRange(String s, char from, char to) {
        StringBuilder b = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c >= from && c <= to) b.append(c);
        }
        char[] r = b.toString().toCharArray();
        Arrays.sort(r);
        return r;
    }
}
