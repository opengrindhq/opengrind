class Solution {
    public List<String> expandPattern(String pattern) {
        List<String> out = new ArrayList<>();
        go(pattern.toCharArray(), 0, out);
        return out;
    }

    private void go(char[] chars, int i, List<String> out) {
        if (i == chars.length) {
            out.add(new String(chars));
            return;
        }
        if (chars[i] == '?') {
            for (char digit = '0'; digit <= '1'; digit++) {
                chars[i] = digit;
                go(chars, i + 1, out);
            }
            chars[i] = '?';
        } else {
            go(chars, i + 1, out);
        }
    }
}
