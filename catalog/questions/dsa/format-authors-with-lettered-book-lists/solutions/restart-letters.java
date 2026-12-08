class Solution {
    public List<String> formatAuthors(List<List<String>> authors) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < authors.size(); i++) {
            List<String> row = authors.get(i);
            out.add((i + 1) + ". " + row.get(0));
            for (int j = 1; j < row.size(); j++) {
                char letter = (char) ('A' + (j - 1));
                out.add(letter + ". " + row.get(j));
            }
        }
        return out;
    }
}
