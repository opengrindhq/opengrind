class Solution {
    public boolean[] camelMatch(String[] queries, String pattern) {
        boolean[] answer = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            String query = queries[q];
            // j: how many pattern letters are found, so pattern[j] is the letter needed next.
            int j = 0;
            boolean ok = true;
            for (int i = 0; i < query.length(); i++) {
                char ch = query.charAt(i);
                if (j < pattern.length() && ch == pattern.charAt(j)) {
                    j++;
                } else if (Character.isUpperCase(ch)) {
                    // A capital letter the pattern cannot supply at this point rules the query out.
                    ok = false;
                    break;
                }
            }
            answer[q] = ok && j == pattern.length();
        }
        return answer;
    }
}
