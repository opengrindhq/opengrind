class Solution {
    public List<List<String>> partition(String s) {
        List<List<String>> result = new ArrayList<>();
        List<String> current = new ArrayList<>(); // the pieces taken so far, shared by every call
        walk(s, 0, current, result);
        return result;
    }

    private void walk(String s, int start, List<String> current, List<List<String>> result) {
        if (start == s.length()) {
            List<String> cut = new ArrayList<>(current); // a copy: current keeps changing
            result.add(cut);
            return;
        }
        for (int end = start + 1; end <= s.length(); end++) {
            String piece = s.substring(start, end);
            String mirrored = new StringBuilder(piece).reverse().toString();
            if (piece.equals(mirrored)) {
                current.add(piece);
                walk(s, end, current, result);
                current.remove(current.size() - 1);
            }
        }
    }
}
