class Solution {
    private String[] tokens;
    private int pos;

    public int evaluate(String expression) {
        tokens = expression.replace("(", " ( ").replace(")", " ) ").trim().split("\\s+");
        pos = 0;
        return parse(new ArrayList<>());
    }

    private int lookup(String name, List<Map<String, Integer>> scopes) {
        for (int i = scopes.size() - 1; i >= 0; i--) {
            Map<String, Integer> scope = scopes.get(i);
            if (scope.containsKey(name)) {
                return scope.get(name);
            }
        }
        return 0;
    }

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
            while (Character.isLetter(tokens[pos].charAt(0)) && !tokens[pos + 1].equals(")")) {
                String name = tokens[pos++];
                scope.put(name, parse(inner));
            }
            int value = parse(inner);
            pos++;
            return value;
        }
        int left = parse(scopes);
        int right = parse(scopes);
        pos++;
        return op.equals("add") ? left + right : left * right;
    }
}
