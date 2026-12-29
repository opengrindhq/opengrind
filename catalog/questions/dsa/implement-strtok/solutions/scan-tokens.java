class Solution {
    public List<String> tokenize(String text, String delimiters) {
        List<String> tokens = new ArrayList<>();
        int i = 0, n = text.length();
        while (i < n) {
            if (delimiters.indexOf(text.charAt(i)) >= 0) {
                i++;
                continue;
            }
            int j = i;
            while (j < n && delimiters.indexOf(text.charAt(j)) < 0) {
                j++;
            }
            String token = text.substring(i, j);
            tokens.add(token);
            i = j;
        }
        return tokens;
    }
}
