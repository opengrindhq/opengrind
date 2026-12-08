class Solution {
    public String digitSum(String s, int k) {
        while (s.length() > k) {
            StringBuilder next = new StringBuilder();
            for (int start = 0; start < s.length(); start += k) {
                int end = Math.min(s.length(), start + k);
                int total = 0;
                for (int i = start; i < end; i++) {
                    total += s.charAt(i) - '0';
                }
                next.append(total);
            }
            s = next.toString();
        }
        return s;
    }
}
