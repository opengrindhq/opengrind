class Solution {
    public String countAndSay(int n) {
        String term = "1";
        for (int step = 1; step < n; step++) {
            StringBuilder next = new StringBuilder();
            int i = 0;
            while (i < term.length()) {
                // Count the run of equal digits starting at i.
                int j = i;
                while (j < term.length() && term.charAt(j) == term.charAt(i)) j++;
                next.append(j - i).append(term.charAt(i));
                i = j;
            }
            term = next.toString();
        }
        return term;
    }
}
