class Solution {
    private String[] tokens;
    private int pos;

    public int evaluate(String expression) {
        tokens = expression.replace("(", " ( ").replace(")", " ) ").trim().split("\\s+");
        pos = 0;
        return parse(new ArrayList<>());
    }

    // Checks the newest table first, so the nearest let wins.
    private int lookup(String name, List<Map<String, Integer>> scopes) {
        for (int i = scopes.size() - 1; i >= 0; i--) {
            Map<String, Integer> table = scopes.get(i);
            if (table.containsKey(name)) {
                return table.get(name);
            }
        }
        return 0;
    }

    // Reads exactly one expression, starting at pos, and returns its value.
    private int parse(List<Map<String, Integer>> scopes) {
        String token = tokens[pos++];
        if (!token.equals("(")) {
            if (Character.isLetter(token.charAt(0))) {
                return lookup(token, scopes);
            }
            return Integer.parseInt(token);
        }
        String op = tokens[pos++];
        if (op.equals("let")) {
            Map<String, Integer> scope = new HashMap<>();
            List<Map<String, Integer>> inner = new ArrayList<>(scopes);
            inner.add(scope);
            // A name followed by something other than the closing parenthesis starts a pair.
            while (Character.isLetter(tokens[pos].charAt(0)) && !tokens[pos + 1].equals(")")) {
                String name = tokens[pos++];
                scope.put(name, parse(inner));
            }
            int body = parse(inner);
            pos++;
            return body;
        }
        int left = parse(scopes);
        int right = parse(scopes);
        int result = op.equals("add") ? left + right : left * right;
        pos++;
        return result;
    }
}
