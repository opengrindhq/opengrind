class Solution {
    public List<String> distinctCharSubsequences(String s) {
        List<String> result = new ArrayList<>();
        boolean[] used = new boolean[26];
        StringBuilder chosen = new StringBuilder();
        go(s, 0, used, chosen, result);
        return result;
    }

    private void go(String s, int start, boolean[] used, StringBuilder chosen, List<String> result) {
        for (int i = start; i < s.length(); i++) {
            int k = s.charAt(i) - 'a';
            if (used[k]) continue;
            used[k] = true;
            chosen.append(s.charAt(i));
            result.add(chosen.toString());
            go(s, i + 1, used, chosen, result);
            chosen.setLength(chosen.length() - 1);
            used[k] = false;
        }
    }
}
