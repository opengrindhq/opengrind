class Solution {
    public String evaluate(String s, List<List<String>> knowledge) {
        Map<String, String> values = new HashMap<>();
        for (List<String> pair : knowledge) values.put(pair.get(0), pair.get(1));
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < s.length()) {
            if (s.charAt(i) == '(') {
                int close = s.indexOf(')', i);
                out.append(values.getOrDefault(s.substring(i + 1, close), "?"));
                i = close + 1;
            } else {
                out.append(s.charAt(i));
                i++;
            }
        }
        return out.toString();
    }
}
