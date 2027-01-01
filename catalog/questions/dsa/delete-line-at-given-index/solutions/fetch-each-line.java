class Solution {
    public String deleteLine(String text, int index) {
        int total = 1;
        for (int i = 0; i < text.length(); i++) {
            if (text.charAt(i) == '\n') total++;
        }
        List<String> kept = new ArrayList<>();
        for (int number = 0; number < total; number++) {
            if (number == index) continue;
            // The text can't say where a line starts, so walk there from the top.
            int start = 0;
            for (int passed = 0; passed < number; passed++) {
                start = text.indexOf('\n', start) + 1;
            }
            int end = text.indexOf('\n', start);
            if (end == -1) end = text.length();
            String line = text.substring(start, end);
            kept.add(line);
        }
        return String.join("\n", kept);
    }
}
