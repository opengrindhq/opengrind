class Solution {
    public List<List<String>> wordSquares(String[] words) {
        int size = words[0].length();
        List<List<String>> squares = new ArrayList<>();
        extend(size, words, new ArrayList<>(), squares);
        return squares;
    }

    private void extend(int size, String[] words, List<String> rows, List<List<String>> squares) {
        int k = rows.size();
        if (k == size) {
            List<String> square = new ArrayList<>(rows);
            squares.add(square);
            return;
        }
        // Row k must start with the letters that column k already holds.
        StringBuilder column = new StringBuilder();
        for (String row : rows) column.append(row.charAt(k));
        String prefix = column.toString();
        for (String word : words) {
            if (word.startsWith(prefix)) {
                rows.add(word);
                extend(size, words, rows, squares);
                rows.remove(rows.size() - 1);
            }
        }
    }
}
