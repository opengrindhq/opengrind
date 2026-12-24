class Solution {
    public String countAndSay(int n) {
        String term = "1";
        for (int number = 2; number <= n; number++) {
            String before = term;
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
            term = nextTerm.toString();
        }
        return term;
    }
}
