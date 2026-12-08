class Solution {
    public String encodeNumber(int num) {
        long v = (long) num + 1;
        StringBuilder sb = new StringBuilder();
        while (v > 1) {
            sb.append(v % 2);
            v /= 2;
        }
        return sb.reverse().toString();
    }
}
