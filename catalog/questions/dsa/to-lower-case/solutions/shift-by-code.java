class Solution {
    public String toLowerCase(String s) {
        StringBuilder out = new StringBuilder();
        for (char ch : s.toCharArray()) {
            int code = ch;
            // 65 is the code of 'A' and 90 the code of 'Z'. Both ends count.
            if (code >= 65 && code <= 90) {
                // Every small letter's code is 32 more than its capital's.
                int small = code + 32;
                out.append((char) small);
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
