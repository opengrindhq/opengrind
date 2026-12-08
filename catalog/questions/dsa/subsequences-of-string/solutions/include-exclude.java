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
        build(s, i + 1, chosen, result);
        chosen.append(s.charAt(i));
        build(s, i + 1, chosen, result);
        chosen.deleteCharAt(chosen.length() - 1);
    }
}
