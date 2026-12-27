class Solution {
    public String csvToJson(String text) {
        String[] pieces = text.split("\n", -1);
        List<String> lines = new ArrayList<>();
        for (String piece : pieces) {
            if (!piece.isEmpty()) lines.add(piece);
        }

        String[] header = lines.get(0).split(",", -1);
        List<String> objects = new ArrayList<>();
        for (String row : lines.subList(1, lines.size())) {
            // Without the -1, split drops empty fields at the end, so a row ending in a comma comes out short.
            String[] values = row.split(",", -1);
            List<String> pairs = new ArrayList<>();
            for (int c = 0; c < header.length; c++) {
                String key = header[c];
                String value = values[c];
                pairs.add("\"" + key + "\":\"" + value + "\"");
            }
            objects.add("{" + String.join(",", pairs) + "}");
        }
        return "[" + String.join(",", objects) + "]";
    }
}
