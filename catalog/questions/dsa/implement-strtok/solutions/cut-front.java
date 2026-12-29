class Solution {
    public List<String> tokenize(String text, String delimiters) {
        List<String> tokens = new ArrayList<>();
        String rest = text;
        while (!rest.isEmpty()) {
            int end = 0;
            while (end < rest.length() && delimiters.indexOf(rest.charAt(end)) < 0) {
                end++;
            }
            if (end > 0) {
                String token = rest.substring(0, end);
                tokens.add(token);
            }
            rest = end < rest.length() ? rest.substring(end + 1) : "";
        }
        return tokens;
    }
}
