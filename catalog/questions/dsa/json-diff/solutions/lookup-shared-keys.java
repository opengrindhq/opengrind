class Solution {
    public List<String> jsonDiff(String a, String b) {
        Map<String, Integer> x = parse(a);
        Map<String, Integer> y = parse(b);
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : x.entrySet()) {
            String key = entry.getKey();
            Integer value = entry.getValue();
            Integer other = y.get(key);
            if (other != null && !other.equals(value)) out.add(key);
        }
        Collections.sort(out);
        return out;
    }

    private static Map<String, Integer> parse(String s) {
        String[] parts = s.substring(s.indexOf('{') + 1, s.lastIndexOf('}')).split(",");
        Map<String, Integer> table = new HashMap<>();
        for (String part : parts) {
            int colon = part.indexOf(':');
            if (colon < 0) continue;
            String key = clean(part.substring(0, colon));
            int value = Integer.parseInt(clean(part.substring(colon + 1)));
            table.put(key, value);
        }
        return table;
    }

    private static String clean(String text) {
        StringBuilder out = new StringBuilder();
        for (char c : text.toCharArray()) {
            if (c != ' ' && c != '"') out.append(c);
        }
        return out.toString();
    }
}
