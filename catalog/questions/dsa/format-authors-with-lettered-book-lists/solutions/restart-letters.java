class Solution {
    public List<String> formatAuthors(List<List<String>> authors) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < authors.size(); i++) {
            int number = i + 1;
            List<String> row = authors.get(i);
            out.add(number + ". " + row.get(0));
            // position counts the books before this one, so it starts at 0 for each author.
            for (int position = 0; position < row.size() - 1; position++) {
                String book = row.get(position + 1);
                char letter = (char) ('A' + position);
                out.add(letter + ". " + book);
            }
        }
        return out;
    }
}
