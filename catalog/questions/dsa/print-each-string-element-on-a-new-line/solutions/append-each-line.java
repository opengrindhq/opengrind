class Solution {
    public String printLines(String[] words) {
        StringBuilder out = new StringBuilder();
        for (String word : words) {
            out.append(word).append('\n');
        }
        return out.toString();
    }
}
