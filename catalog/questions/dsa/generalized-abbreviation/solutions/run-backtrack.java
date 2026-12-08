class Solution {
    public List<String> generateAbbreviations(String word) {
        List<String> result = new ArrayList<>();
        walk(word, 0, false, new StringBuilder(), result);
        return result;
    }

    private void walk(String word, int i, boolean lastWasNumber, StringBuilder current, List<String> result) {
        if (i == word.length()) {
            result.add(current.toString());
            return;
        }
        int keep = current.length();
        current.append(word.charAt(i));
        walk(word, i + 1, false, current, result);
        current.setLength(keep);
        if (!lastWasNumber) {
            for (int end = i + 1; end <= word.length(); end++) {
                current.append(end - i);
                walk(word, end, true, current, result);
                current.setLength(keep);
            }
        }
    }
}
