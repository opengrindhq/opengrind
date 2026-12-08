class Solution {
    public List<String> splitWordsBySeparator(String[] words, char separator) {
        List<String> result = new ArrayList<>();
        for (String word : words) {
            StringBuilder piece = new StringBuilder();
            for (char ch : word.toCharArray()) {
                if (ch == separator) {
                    if (piece.length() > 0) result.add(piece.toString());
                    piece.setLength(0);
                } else {
                    piece.append(ch);
                }
            }
            if (piece.length() > 0) result.add(piece.toString());
        }
        return result;
    }
}
