class Solution {
    public String decodeAtIndex(String s, int k) {
        StringBuilder tape = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch >= '2' && ch <= '9') {
                String copy = tape.toString();
                for (int times = 1; times < ch - '0'; times++) {
                    tape.append(copy);
                }
            } else {
                tape.append(ch);
            }
        }
        return String.valueOf(tape.charAt(k - 1));
    }
}
