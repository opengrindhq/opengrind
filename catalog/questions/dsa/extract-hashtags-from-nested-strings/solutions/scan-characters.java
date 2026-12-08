class Solution {
    public List<String> extractHashtagStrings(String[][] rows) {
        List<String> result = new ArrayList<>();
        for (String[] row : rows) {
            for (String s : row) {
                for (int i = 0; i < s.length(); i++) {
                    if (s.charAt(i) == '#' && (i == 0 || s.charAt(i - 1) == ' ') && i + 1 < s.length() && Character.isLetterOrDigit(s.charAt(i + 1))) {
                        result.add(s);
                        break;
                    }
                }
            }
        }
        return result;
    }
}
