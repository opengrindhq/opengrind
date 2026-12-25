class Solution {
    public List<String> allPermutations(String s) {
        List<String> out = new ArrayList<>();
        build(s, new boolean[s.length()], new StringBuilder(), out);
        return out;
    }

    private void build(String s, boolean[] used, StringBuilder chosen, List<String> out) {
        int position = chosen.length(); // the position this call fills
        if (position == s.length()) {
            String word = chosen.toString();
            out.add(word);
            return;
        }
        for (int i = 0; i < s.length(); i++) {
            if (used[i]) continue;
            used[i] = true;
            chosen.append(s.charAt(i));
            build(s, used, chosen, out);
            // Taken back, so the next piece starts from the same word. Only the pictures read this variable.
            char taken = chosen.charAt(position);
            chosen.deleteCharAt(position);
            used[i] = false;
        }
    }
}
