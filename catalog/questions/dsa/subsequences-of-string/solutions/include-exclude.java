class Solution {
    public List<String> subsequences(String s) {
        List<String> result = new ArrayList<>();
        build(s, 0, new StringBuilder(), result);
        return result;
    }

    private void build(String s, int i, StringBuilder chosen, List<String> result) {
        if (i == s.length()) {
            if (chosen.length() > 0) result.add(chosen.toString());
            return;
        }
        build(s, i + 1, chosen, result); // drop this letter
        chosen.append(s.charAt(i)); // keep this letter
        build(s, i + 1, chosen, result);
        chosen.deleteCharAt(chosen.length() - 1); // take it back off
    }
}
