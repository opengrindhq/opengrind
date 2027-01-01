class Solution {
    public String digitSum(String s, int k) {
        while (s.length() > k) {
            StringBuilder joined = new StringBuilder();
            for (int start = 0; start < s.length(); start += k) {
                String chunk = s.substring(start, Math.min(start + k, s.length()));
                int total = 0;
                for (char digit : chunk.toCharArray()) {
                    total += digit - '0';
                }
                joined.append(total);
            }
            s = joined.toString();
        }
        return s;
    }
}
