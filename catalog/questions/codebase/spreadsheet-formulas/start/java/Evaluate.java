import java.util.ArrayList;
import java.util.List;
import java.util.function.Function;

/** Works out a formula's tree. Other cells are read through a function the sheet passes in. */
final class Evaluate {
    private Evaluate() {}

    /** The value of tree. read gives another cell's value, or null when it is empty. */
    static Value evaluate(Expr tree, Function<String, Value> read) {
        if (tree instanceof NumberExpr n) return Value.of(n.value());
        if (tree instanceof ErrorExpr e) return e.value();
        if (tree instanceof RefExpr r) {
            Value value = read.apply(Addresses.name(r.column(), r.row()));
            return value == null ? Value.of(0) : value;
        }
        if (tree instanceof NegateExpr n) {
            Value value = evaluate(n.operand(), read);
            return value.isError() ? value : Value.of(-value.number);
        }
        if (tree instanceof BinaryExpr b) {
            Value left = evaluate(b.left(), read), right = evaluate(b.right(), read);
            Value error = Values.firstError(List.of(left, right));
            return error != null ? error : apply(b.op(), left.number, right.number);
        }
        if (tree instanceof CallExpr c) {
            List<Value> items = arguments(c.args(), read);
            Value error = Values.firstError(items);
            if (error != null) return error;
            return call(c.function(), items);
        }
        throw new IllegalArgumentException("not a formula tree: " + tree);
    }

    /** Every value a function is given. Empty cells inside a range are left out. */
    private static List<Value> arguments(List<Expr> args, Function<String, Value> read) {
        List<Value> items = new ArrayList<>();
        for (Expr arg : args) {
            if (arg instanceof RangeExpr range) {
                for (String name : Addresses.cellsBetween(range.first(), range.last())) {
                    Value value = read.apply(name);
                    if (value != null) items.add(value);
                }
            } else {
                items.add(evaluate(arg, read));
            }
        }
        return items;
    }

    private static Value apply(char op, double left, double right) {
        switch (op) {
            case '+': return Value.of(left + right);
            case '-': return Value.of(left - right);
            case '*': return Value.of(left * right);
            default:
                try {
                    return Value.of((long) left / (long) right);
                } catch (ArithmeticException e) {
                    return Values.DIV_ZERO;
                }
        }
    }

    private static Value call(String function, List<Value> items) {
        if (function.equals("SUM")) {
            double total = 0;
            for (Value item : items) total += item.number;
            return Value.of(total);
        }
        if (items.isEmpty()) return Value.of(0);
        double best = items.get(0).number;
        for (Value item : items) {
            best = function.equals("MIN") ? Math.min(best, item.number) : Math.max(best, item.number);
        }
        return Value.of(best);
    }
}
