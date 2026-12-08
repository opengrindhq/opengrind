class Solution {
    public List<List<String>> wordSquares(String[] words) {
        int size = words[0].length();
        // Every word filed under each of its prefixes, so a row can be looked up by the letters it must start with.
        Map<String, List<String>> byPrefix = new HashMap<>();
        for (String word : words) {
            for (int end = 0; end <= size; end++) {
                byPrefix.computeIfAbsent(word.substring(0, end), key -> new ArrayList<>()).add(word);
            }
        }
        List<List<String>> squares = new ArrayList<>();
        build(size, byPrefix, new ArrayList<>(), squares);
        return squares;
    }

    private void build(int size, Map<String, List<String>> byPrefix, List<String> rows,
                       List<List<String>> squares) {
        int k = rows.size();
        if (k == size) {
            squares.add(new ArrayList<>(rows));
            return;
        }
        // Row k must start with the letters that column k already holds.
        StringBuilder prefix = new StringBuilder();
        for (String row : rows) prefix.append(row.charAt(k));
        for (String word : byPrefix.getOrDefault(prefix.toString(), Collections.emptyList())) {
            rows.add(word);
            build(size, byPrefix, rows, squares);
            rows.remove(rows.size() - 1);
        }
    }
}
