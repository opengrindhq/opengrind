class Solution {
    public List<String> parseAcceptLanguage(String header) {
        List<Map.Entry<Double, String>> entries = new ArrayList<>();
        for (String part : header.split(",")) {
            part = part.trim();
            int semi = part.indexOf(';');
            String tag = semi < 0 ? part : part.substring(0, semi);
            // No weight written means 1.
            double weight = semi < 0 ? 1.0 : Double.parseDouble(part.substring(semi + 3));
            if (weight > 0) {
                entries.add(new AbstractMap.SimpleEntry<>(weight, tag));
            }
        }
        // Stable: entries with equal weights keep their header order.
        entries.sort((x, y) -> Double.compare(y.getKey(), x.getKey()));
        List<String> out = new ArrayList<>();
        for (Map.Entry<Double, String> e : entries) {
            out.add(e.getValue());
        }
        return out;
    }
}
