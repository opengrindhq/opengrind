class Solution {
    private static class Fn {
        final List<String> params;
        final List<String> body;

        Fn(List<String> params, List<String> body) {
            this.params = params;
            this.body = body;
        }
    }

    private static class Parser {
        private final List<String> tokens;
        private final Map<String, Integer> env;
        private final Map<String, Fn> fns;
        private int pos = 0;

        Parser(List<String> tokens, Map<String, Integer> env, Map<String, Fn> fns) {
            this.tokens = tokens;
            this.env = env;
            this.fns = fns;
        }

        private String peek() {
            return pos < tokens.size() ? tokens.get(pos) : "";
        }

        private String take() {
            return tokens.get(pos++);
        }

        int expr() {
            int value = term();
            while (peek().equals("+") || peek().equals("-")) {
                String op = take();
                int right = term();
                value = op.equals("+") ? value + right : value - right;
            }
            return value;
        }

        int term() {
            int value = factor();
            while (peek().equals("*")) {
                take();
                value = value * factor();
            }
            return value;
        }

        int factor() {
            String tok = take();
            if (tok.equals("-")) return -factor();
            if (tok.equals("(")) {
                int value = expr();
                take();
                return value;
            }
            if (Character.isDigit(tok.charAt(0))) return Integer.parseInt(tok);
            if (!peek().equals("(")) return env.get(tok);
            take();
            List<Integer> args = new ArrayList<>();
            if (!peek().equals(")")) {
                args.add(expr());
                while (peek().equals(",")) {
                    take();
                    args.add(expr());
                }
            }
            take();
            Fn fn = fns.get(tok);
            Map<String, Integer> local = new HashMap<>();
            for (int i = 0; i < fn.params.size(); i++) local.put(fn.params.get(i), args.get(i));
            return new Parser(fn.body, local, fns).expr();
        }
    }

    private static List<String> tokenize(String line) {
        List<String> out = new ArrayList<>();
        int i = 0;
        while (i < line.length()) {
            char c = line.charAt(i);
            if (c == ' ') {
                i++;
                continue;
            }
            int j = i + 1;
            if (Character.isDigit(c)) {
                while (j < line.length() && Character.isDigit(line.charAt(j))) j++;
            } else if (Character.isLetter(c)) {
                while (j < line.length() && Character.isLetter(line.charAt(j))) j++;
            }
            out.add(line.substring(i, j));
            i = j;
        }
        return out;
    }

    public int runProgram(List<String> lines) {
        Map<String, Fn> fns = new HashMap<>();
        for (int k = 0; k < lines.size() - 1; k++) {
            List<String> t = tokenize(lines.get(k));
            List<String> params = new ArrayList<>();
            int i = 3;
            while (!t.get(i).equals(")")) {
                if (!t.get(i).equals(",")) params.add(t.get(i));
                i++;
            }
            fns.put(t.get(1), new Fn(params, t.subList(i + 2, t.size())));
        }
        List<String> last = tokenize(lines.get(lines.size() - 1));
        return new Parser(last, new HashMap<>(), fns).expr();
    }
}
