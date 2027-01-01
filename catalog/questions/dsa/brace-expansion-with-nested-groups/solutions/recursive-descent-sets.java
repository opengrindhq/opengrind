class Solution {
    private String expr;
    private int pos;

    public List<String> expandBraces(String expression) {
        this.expr = expression;
        this.pos = 0;
        return new ArrayList<>(parseUnion());
    }

    private TreeSet<String> parseUnion() {
        TreeSet<String> options = parseProduct();
        while (pos < expr.length() && expr.charAt(pos) == ',') {
            pos++;
            options.addAll(parseProduct());
        }
        return options;
    }

    private TreeSet<String> parseProduct() {
        TreeSet<String> words = new TreeSet<>();
        words.add("");
        while (pos < expr.length() && expr.charAt(pos) != ',' && expr.charAt(pos) != '}') {
            TreeSet<String> atom = new TreeSet<>();
            if (expr.charAt(pos) == '{') {
                pos++;
                atom = parseUnion();
                pos++;  // the closing brace
            } else {
                atom.add(String.valueOf(expr.charAt(pos)));
                pos++;
            }
            TreeSet<String> joined = new TreeSet<>();
            for (String a : words) {
                for (String b : atom) joined.add(a + b);
            }
            words = joined;
        }
        return words;
    }
}
