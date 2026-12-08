class Solution {
    public String deleteLine(String text, int index) {
        String[] lines = text.split("\n", -1);
        List<String> kept = new ArrayList<>();
        for (int i = 0; i < lines.length; i++) {
            if (i != index) kept.add(lines[i]);
        }
        return String.join("\n", kept);
    }
}
