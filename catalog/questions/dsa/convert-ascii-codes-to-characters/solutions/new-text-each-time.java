class Solution {
    public String asciiToString(int[] codes) {
        String text = "";
        for (int i = 0; i < codes.length; i++) {
            int code = codes[i];
            char ch = (char) code;
            text = text + ch;
        }
        return text;
    }
}
