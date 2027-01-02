class Solution {
    public List<String> formatAuthors(List<List<String>> authors) {
        // First, every author's numbered line.
        List<String> out = new ArrayList<>();
        for (int i = 0; i < authors.size(); i++) {
            out.add((i + 1) + ". " + authors.get(i).get(0));
        }
        // Then slip each author's books in below that author's line.
        int at = 0;
        for (List<String> row : authors) {
            at++;
            for (int position = 0; position < row.size() - 1; position++) {
                String book = row.get(position + 1);
                char letter = (char) ('A' + position);
                out.add(at, letter + ". " + book);
                at++;
            }
        }
        return out;
    }
}
