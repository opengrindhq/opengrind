class Solution {
    public String asciiToString(int[] codes) {
        StringBuilder pieces = new StringBuilder();
        for (int i = 0; i < codes.length; i++) {
            int code = codes[i];
            char ch = (char) code;
            pieces.append(ch);
        }
        return pieces.toString();
    }
}
