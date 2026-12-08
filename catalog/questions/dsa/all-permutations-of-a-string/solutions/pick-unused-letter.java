class Solution {
    public List<String> allPermutations(String s) {
        List<String> out = new ArrayList<>();
        build(s, new boolean[s.length()], new StringBuilder(), out);
        return out;
    }

    private void build(String s, boolean[] used, StringBuilder chosen, List<String> out) {
        if (chosen.length() == s.length()) {
            out.add(chosen.toString());
            return;
        }
        for (int i = 0; i < s.length(); i++) {
            if (used[i]) continue;
            used[i] = true;
            chosen.append(s.charAt(i));
            build(s, used, chosen, out);
            chosen.deleteCharAt(chosen.length() - 1);
            used[i] = false;
        }
    }
}
