class Solution {
    public String asciiToString(int[] codes) {
        StringBuilder sb = new StringBuilder();
        for (int code : codes) {
            sb.append((char) code);
        }
        return sb.toString();
    }
}
