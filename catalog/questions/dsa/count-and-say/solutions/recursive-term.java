class Solution {
    public String countAndSay(int n) {
        if (n == 1) return "1";
        String before = countAndSay(n - 1);
        StringBuilder nextTerm = new StringBuilder();
        int end = 0;
        while (end < before.length()) {
            // The next run starts where the last one stopped.
            int start = end;
            char digit = before.charAt(start);
            while (end < before.length() && before.charAt(end) == digit) end++;
            int length = end - start;
            nextTerm.append(length).append(digit);
        }
        return nextTerm.toString();
    }
}
