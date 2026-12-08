class Solution {
    public List<String> jsonDiff(String a, String b) {
        Map<String, Integer> x = parse(a);
        Map<String, Integer> y = parse(b);
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : x.entrySet()) {
            Integer other = y.get(entry.getKey());
            if (other != null && !other.equals(entry.getValue())) {
                out.add(entry.getKey());
            }
        }
        Collections.sort(out);
        return out;
    }

    private static Map<String, Integer> parse(String s) {
        Map<String, Integer> out = new HashMap<>();
        String body = s.substring(s.indexOf('{') + 1, s.lastIndexOf('}'));
        for (String part : body.split(",")) {
            int colon = part.indexOf(':');
            if (colon < 0) continue;
            out.put(clean(part.substring(0, colon)), Integer.parseInt(clean(part.substring(colon + 1))));
        }
        return out;
    }

    private static String clean(String text) {
        StringBuilder out = new StringBuilder();
        for (char c : text.toCharArray()) {
            if (c != ' ' && c != '"') out.append(c);
        }
        return out.toString();
    }
}
