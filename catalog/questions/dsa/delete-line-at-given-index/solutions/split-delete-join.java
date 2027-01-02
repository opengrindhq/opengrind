class Solution {
    public String deleteLine(String text, int index) {
        String[] lines = text.split("\n", -1);  // -1 keeps the empty lines at the end
        List<String> kept = new ArrayList<>();
        for (int number = 0; number < lines.length; number++) {
            if (number != index) kept.add(lines[number]);
        }
        return String.join("\n", kept);
    }
}
