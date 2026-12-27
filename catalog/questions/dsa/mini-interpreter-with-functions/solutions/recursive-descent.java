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
        private final Map<String, Fn> functions;
        private int pos = 0;

        Parser(List<String> tokens, Map<String, Integer> env, Map<String, Fn> functions) {
            this.tokens = tokens;
            this.env = env;
            this.functions = functions;
        }

        private String peek() {
            return pos < tokens.size() ? tokens.get(pos) : "";
        }

        private String take() {
            return tokens.get(pos++);
        }

        int expr() {
            int total = term();
            while (peek().equals("+") || peek().equals("-")) {
                String op = take();
                int right = term();
                total = op.equals("+") ? total + right : total - right;
            }
            return total;
        }

        int term() {
            int product = factor();
            while (peek().equals("*")) {
                take();
                int by = factor();
                product = product * by;
            }
            return product;
        }

        int factor() {
            String tok = take();
            if (tok.equals("-")) return -factor();
            if (tok.equals("(")) {
                int inside = expr();
                take();
                return inside;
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
            return call(tok, args);
        }

        int call(String name, List<Integer> args) {
            Fn fn = functions.get(name);
            Map<String, Integer> local = new HashMap<>();
            for (int i = 0; i < fn.params.size(); i++) local.put(fn.params.get(i), args.get(i));
            int result = new Parser(fn.body, local, functions).expr();
            return result;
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

    private static Map<String, Fn> readDefinitions(List<String> lines) {
        Map<String, Fn> table = new HashMap<>();
        for (String line : lines) {
            List<String> tokens = tokenize(line);
            List<String> params = new ArrayList<>();
            int i = 3;
            while (!tokens.get(i).equals(")")) {
                if (!tokens.get(i).equals(",")) params.add(tokens.get(i));
                i++;
            }
            table.put(tokens.get(1), new Fn(params, tokens.subList(i + 2, tokens.size())));
        }
        return table;
    }

    public int runProgram(List<String> lines) {
        Map<String, Fn> functions = readDefinitions(lines.subList(0, lines.size() - 1));
        List<String> last = tokenize(lines.get(lines.size() - 1));
        Parser main = new Parser(last, new HashMap<>(), functions);
        int answer = main.expr();
        return answer;
    }
}
