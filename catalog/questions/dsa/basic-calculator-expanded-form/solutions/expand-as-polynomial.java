class Solution {
    private Map<String, Integer> known;
    private String[] tokens;
    private int pos;

    public List<String> expandExpression(String expression, String[] evalvars, int[] evalints) {
        known = new HashMap<>();
        for (int i = 0; i < evalvars.length; i++) {
            known.put(evalvars[i], evalints[i]);
        }
        tokens = expression.split(" ");
        pos = 0;
        Map<List<String>, Long> total = expr();
        List<List<String>> keys = new ArrayList<>();
        for (Map.Entry<List<String>, Long> entry : total.entrySet()) {
            if (entry.getValue() != 0) {
                keys.add(entry.getKey());
            }
        }
        keys.sort((a, b) -> {
            if (a.size() != b.size()) {
                return b.size() - a.size();
            }
            for (int i = 0; i < a.size(); i++) {
                int diff = a.get(i).compareTo(b.get(i));
                if (diff != 0) {
                    return diff;
                }
            }
            return 0;
        });
        List<String> answer = new ArrayList<>();
        for (List<String> key : keys) {
            StringBuilder text = new StringBuilder(String.valueOf(total.get(key)));
            for (String name : key) {
                text.append("*").append(name);
            }
            answer.add(text.toString());
        }
        return answer;
    }

    private Map<List<String>, Long> constant(long value) {
        Map<List<String>, Long> poly = new HashMap<>();
        poly.put(new ArrayList<>(), value);
        return poly;
    }

    private Map<List<String>, Long> multiply(Map<List<String>, Long> left, Map<List<String>, Long> right) {
        Map<List<String>, Long> product = new HashMap<>();
        for (Map.Entry<List<String>, Long> a : left.entrySet()) {
            for (Map.Entry<List<String>, Long> b : right.entrySet()) {
                List<String> key = new ArrayList<>(a.getKey());
                key.addAll(b.getKey());
                Collections.sort(key);
                product.merge(key, a.getValue() * b.getValue(), Long::sum);
            }
        }
        return product;
    }

    private Map<List<String>, Long> factor() {
        String token = tokens[pos++];
        if (token.equals("(")) {
            Map<List<String>, Long> inner = expr();
            pos++;  // the closing bracket
            return inner;
        }
        if (Character.isDigit(token.charAt(0))) {
            return constant(Long.parseLong(token));
        }
        if (known.containsKey(token)) {
            return constant(known.get(token));
        }
        Map<List<String>, Long> poly = new HashMap<>();
        List<String> key = new ArrayList<>();
        key.add(token);
        poly.put(key, 1L);
        return poly;
    }

    private Map<List<String>, Long> term() {
        Map<List<String>, Long> result = factor();
        while (pos < tokens.length && tokens[pos].equals("*")) {
            pos++;
            result = multiply(result, factor());
        }
        return result;
    }

    private Map<List<String>, Long> expr() {
        Map<List<String>, Long> result = term();
        while (pos < tokens.length && (tokens[pos].equals("+") || tokens[pos].equals("-"))) {
            long sign = tokens[pos].equals("+") ? 1 : -1;
            pos++;
            for (Map.Entry<List<String>, Long> entry : term().entrySet()) {
                result.merge(entry.getKey(), sign * entry.getValue(), Long::sum);
            }
        }
        return result;
    }
}
