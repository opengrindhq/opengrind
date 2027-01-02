class Solution {
    public List<String> extractHashtagStrings(String[][] rows) {
        List<String> result = new ArrayList<>();
        for (String[] row : rows) {
            for (String s : row) {
                for (int i = 0; i < s.length(); i++) {
                    if (s.charAt(i) != '#') continue;
                    // Past either end of the string counts as a space.
                    char before = i > 0 ? s.charAt(i - 1) : ' ';
                    char after = i + 1 < s.length() ? s.charAt(i + 1) : ' ';
                    boolean isTag = before == ' ' && Character.isLetterOrDigit(after);
                    if (isTag) {
                        result.add(s);
                        break;
                    }
                }
            }
        }
        return result;
    }
}
