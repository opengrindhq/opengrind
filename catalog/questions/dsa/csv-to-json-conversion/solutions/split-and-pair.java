class Solution {
    public String csvToJson(String text) {
        List<String> lines = new ArrayList<>();
        for (String line : text.split("\n")) {
            if (!line.isEmpty()) lines.add(line);
        }
        String[] header = lines.get(0).split(",", -1);
        StringBuilder out = new StringBuilder("[");
        for (int r = 1; r < lines.size(); r++) {
            String[] values = lines.get(r).split(",", -1);
            if (r > 1) out.append(",");
            out.append("{");
            for (int c = 0; c < header.length; c++) {
                if (c > 0) out.append(",");
                out.append("\"").append(header[c]).append("\":\"").append(values[c]).append("\"");
            }
            out.append("}");
        }
        return out.append("]").toString();
    }
}
