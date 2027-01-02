class Solution {
    public List<String> extractHashtagStrings(String[][] rows) {
        List<String> result = new ArrayList<>();
        for (String[] row : rows) {
            for (String s : row) {
                String[] words = s.split(" ");
                for (String word : words) {
                    boolean isTag = word.length() > 1 && word.charAt(0) == '#' && Character.isLetterOrDigit(word.charAt(1));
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
