class Solution {
    public String evaluate(String s, List<List<String>> knowledge) {
        Map<String, String> values = new HashMap<>();
        for (List<String> entry : knowledge) values.put(entry.get(0), entry.get(1));
        StringBuilder parts = new StringBuilder();
        int i = 0;
        while (i < s.length()) {
            char ch = s.charAt(i);
            if (ch == '(') {
                int close = s.indexOf(')', i);
                String key = s.substring(i + 1, close);
                parts.append(values.getOrDefault(key, "?"));
                i = close + 1;
            } else {
                parts.append(ch);
                i += 1;
            }
        }
        return parts.toString();
    }
}
