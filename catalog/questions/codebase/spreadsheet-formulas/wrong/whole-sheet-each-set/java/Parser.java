import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** A formula's tree. */
interface Expr {}

record NumberExpr(double value) implements Expr {}

record ErrorExpr(Value value) implements Expr {}

record RefExpr(int column, int row) implements Expr {}

record RangeExpr(Address first, Address last) implements Expr {}

record NegateExpr(Expr operand) implements Expr {}

record BinaryExpr(char op, Expr left, Expr right) implements Expr {}

record CallExpr(String function, List<Expr> args) implements Expr {}

/**
 * Builds a tree from a formula's tokens.
 *
 * <pre>
 * expression := term (("+" | "-") term)*
 * term       := factor (("*" | "/") factor)*
 * factor     := number | address | "-" factor | "(" expression ")" | function "(" argument ("," argument)* ")"
 * argument   := range | expression
 * </pre>
 */
final class Parser {
    static final List<String> FUNCTIONS = List.of("SUM", "MIN", "MAX");

    private final List<Token> tokens;
    private int at = 0;

    private Parser(List<Token> tokens) {
        this.tokens = tokens;
    }

    /** The tree of a formula's text, written without its leading =. */
    static Expr parse(String text) throws FormulaException {
        Parser reader = new Parser(Tokens.tokenize(text));
        Expr tree = reader.expression();
        if (reader.peek() != null) throw new FormulaException("unexpected '" + reader.peek().text() + "'");
        return tree;
    }

    private Token peek() {
        return at < tokens.size() ? tokens.get(at) : null;
    }

    private Token take() throws FormulaException {
        Token token = peek();
        if (token == null) throw new FormulaException("expected more");
        at++;
        return token;
    }

    private Token take(Token.Kind kind) throws FormulaException {
        Token token = peek();
        if (token == null || token.kind() != kind) throw new FormulaException("expected " + kind);
        at++;
        return token;
    }

    private boolean atOperator(String ops) {
        Token token = peek();
        return token != null && token.kind() == Token.Kind.OPERATOR && ops.contains(token.text());
    }

    private Expr expression() throws FormulaException {
        Expr tree = term();
        while (atOperator("+-")) {
            char op = take().text().charAt(0);
            tree = new BinaryExpr(op, tree, term());
        }
        return tree;
    }

    private Expr term() throws FormulaException {
        Expr tree = factor();
        while (atOperator("*/")) {
            char op = take().text().charAt(0);
            tree = new BinaryExpr(op, tree, factor());
        }
        return tree;
    }

    private Expr factor() throws FormulaException {
        Token token = take();
        switch (token.kind()) {
            case NUMBER: {
                Double number = Values.parseNumber(token.text());
                if (number == null) throw new FormulaException("bad number '" + token.text() + "'");
                return new NumberExpr(number);
            }
            case OPERATOR:
                if (token.text().equals("-")) return new NegateExpr(factor());
                break;
            case OPEN: {
                Expr tree = expression();
                take(Token.Kind.CLOSE);
                return tree;
            }
            case NAME: {
                Token next = peek();
                if (next != null && next.kind() == Token.Kind.OPEN) return call(token.text());
                return reference(token.text());
            }
            default:
                break;
        }
        throw new FormulaException("unexpected '" + token.text() + "'");
    }

    private Expr call(String function) throws FormulaException {
        if (!FUNCTIONS.contains(function)) throw new FormulaException("unknown function " + function);
        take(Token.Kind.OPEN);
        List<Expr> args = new ArrayList<>();
        args.add(argument());
        while (peek() != null && peek().kind() == Token.Kind.COMMA) {
            take();
            args.add(argument());
        }
        take(Token.Kind.CLOSE);
        return new CallExpr(function, args);
    }

    private Expr argument() throws FormulaException {
        Token token = peek();
        if (token != null && token.kind() == Token.Kind.RANGE) {
            take();
            String[] corners = token.text().split(":", -1);
            Address first = Addresses.parse(corners[0]), last = Addresses.parse(corners[1]);
            if (first == null || last == null) return new ErrorExpr(Values.REF);
            return new RangeExpr(first, last);
        }
        return expression();
    }

    /** The names of every cell a tree reads, ranges included. A stack, not recursion, so any formula fits. */
    static Set<String> cellsRead(Expr tree) {
        Set<String> names = new HashSet<>();
        Deque<Expr> stack = new ArrayDeque<>();
        stack.push(tree);
        while (!stack.isEmpty()) {
            Expr node = stack.pop();
            if (node instanceof RefExpr r) names.add(Addresses.name(r.column(), r.row()));
            else if (node instanceof RangeExpr range) names.addAll(Addresses.cellsBetween(range.first(), range.last()));
            else if (node instanceof NegateExpr n) stack.push(n.operand());
            else if (node instanceof BinaryExpr b) {
                stack.push(b.left());
                stack.push(b.right());
            } else if (node instanceof CallExpr c) c.args().forEach(stack::push);
        }
        return names;
    }

    /** A tree for one cell's address, or #REF! when the address can't be in the sheet. */
    static Expr reference(String name) {
        Address where = Addresses.parse(name);
        return where == null ? new ErrorExpr(Values.REF) : new RefExpr(where.column(), where.row());
    }
}
