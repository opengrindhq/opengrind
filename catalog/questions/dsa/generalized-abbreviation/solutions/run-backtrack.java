class Solution {
    public List<String> generateAbbreviations(String word) {
        List<String> result = new ArrayList<>();
        walk(word, 0, false, new StringBuilder(), result);
        return result;
    }

    // written holds the form so far, shared by every call
    private void walk(String word, int i, boolean lastWasNumber, StringBuilder written, List<String> result) {
        if (i == word.length()) {
            String form = written.toString();
            result.add(form);
            return;
        }
        int before = written.length();
        written.append(word.charAt(i));  // keep this letter
        walk(word, i + 1, false, written, result);
        written.setLength(before);
        if (!lastWasNumber) {  // two numbers in a row would read as one
            for (int end = i + 1; end <= word.length(); end++) {
                int length = end - i;
                written.append(length);  // replace the run from i up to end
                walk(word, end, true, written, result);
                written.setLength(before);
            }
        }
    }
}
