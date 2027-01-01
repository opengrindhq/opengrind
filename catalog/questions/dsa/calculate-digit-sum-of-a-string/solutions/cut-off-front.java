class Solution {
    public String digitSum(String s, int k) {
        while (s.length() > k) {
            StringBuilder joined = new StringBuilder();
            String rest = s;
            while (!rest.isEmpty()) {
                int size = Math.min(k, rest.length());
                String chunk = rest.substring(0, size);
                rest = rest.substring(size);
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
