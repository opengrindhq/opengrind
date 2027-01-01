class Solution {
    private TreeSet<String> words;

    public List<String> expandBraces(String expression) {
        words = new TreeSet<>();
        expand(expression);
        return new ArrayList<>(words);
    }

    private void expand(String current) {
        int close = current.indexOf('}');
        if (close == -1) {
            words.add(current);
            return;
        }
        // The nearest opening brace before the first closing one: nothing is nested between them.
        int start = current.lastIndexOf('{', close);
        String[] options = current.substring(start + 1, close).split(",");
        for (String option : options) {
            expand(current.substring(0, start) + option + current.substring(close + 1));
        }
    }
}
