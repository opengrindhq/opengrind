import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * Just enough JSON for the recorder: objects (LinkedHashMap), arrays (List), strings, whole numbers (Long), other numbers
 * (Double), booleans and null. A pointer of the trace ({"$": "o3"}) is a {@link Ptr} until it is written.
 */
final class RecorderJson {
    private final String text;
    private int pos;

    private RecorderJson(String text) { this.text = text; }

    /** {"$": id}: an object of the trace, or an endless number ("inf", "-inf"). */
    record Ptr(String id) {}

    static Object parse(String text) {
        RecorderJson p = new RecorderJson(text);
        Object v = p.value();
        p.space();
        if (p.pos != text.length()) throw new IllegalArgumentException("trailing characters in JSON");
        return v;
    }

    private void space() {
        while (pos < text.length() && Character.isWhitespace(text.charAt(pos))) pos++;
    }

    private Object value() {
        space();
        if (pos >= text.length()) throw new IllegalArgumentException("JSON ends early");
        char c = text.charAt(pos);
        switch (c) {
            case '{': {
                pos++;
                Map<String, Object> out = new LinkedHashMap<>();
                space();
                if (text.charAt(pos) == '}') { pos++; return out; }
                while (true) {
                    space();
                    String key = string();
                    space();
                    pos++; // :
                    out.put(key, value());
                    space();
                    if (text.charAt(pos++) == '}') return out;
                }
            }
            case '[': {
                pos++;
                List<Object> out = new ArrayList<>();
                space();
                if (text.charAt(pos) == ']') { pos++; return out; }
                while (true) {
                    out.add(value());
                    space();
                    if (text.charAt(pos++) == ']') return out;
                }
            }
            case '"': return string();
            case 't': pos += 4; return Boolean.TRUE;
            case 'f': pos += 5; return Boolean.FALSE;
            case 'n': pos += 4; return null;
            default: return number();
        }
    }

    private String string() {
        StringBuilder out = new StringBuilder();
        pos++;
        while (true) {
            char c = text.charAt(pos++);
            if (c == '"') return out.toString();
            if (c != '\\') { out.append(c); continue; }
            char e = text.charAt(pos++);
            switch (e) {
                case 'n': out.append('\n'); break;
                case 't': out.append('\t'); break;
                case 'r': out.append('\r'); break;
                case 'b': out.append('\b'); break;
                case 'f': out.append('\f'); break;
                case 'u': out.append((char) Integer.parseInt(text.substring(pos, pos + 4), 16)); pos += 4; break;
                default: out.append(e);
            }
        }
    }

    private Object number() {
        int start = pos;
        boolean whole = true;
        while (pos < text.length() && "+-0123456789.eE".indexOf(text.charAt(pos)) >= 0) {
            char c = text.charAt(pos++);
            if (c == '.' || c == 'e' || c == 'E') whole = false;
        }
        String s = text.substring(start, pos);
        if (whole) {
            try { return Long.parseLong(s); } catch (NumberFormatException e) { return Double.parseDouble(s); }
        }
        return Double.parseDouble(s);
    }

    // ------------------------------------------------------------------ writing, as Python's json.dumps(ensure_ascii=True)

    static String write(Object v) {
        StringBuilder out = new StringBuilder();
        write(out, v);
        return out.toString();
    }

    @SuppressWarnings("unchecked")
    static void write(StringBuilder out, Object v) {
        if (v == null) out.append("null");
        else if (v instanceof Boolean) out.append(v);
        else if (v instanceof Long || v instanceof Integer) out.append(v);
        else if (v instanceof Double d) out.append(number(d));
        else if (v instanceof String s) string(out, s);
        else if (v instanceof Ptr p) { out.append("{\"$\":"); string(out, p.id()); out.append('}'); }
        else if (v instanceof Map) {
            out.append('{');
            boolean first = true;
            for (Map.Entry<String, Object> e : ((Map<String, Object>) v).entrySet()) {
                if (!first) out.append(',');
                first = false;
                string(out, e.getKey());
                out.append(':');
                write(out, e.getValue());
            }
            out.append('}');
        } else if (v instanceof List) {
            out.append('[');
            boolean first = true;
            for (Object x : (List<Object>) v) {
                if (!first) out.append(',');
                first = false;
                write(out, x);
            }
            out.append(']');
        } else if (v instanceof Object[] a) {
            write(out, java.util.Arrays.asList(a));
        } else throw new IllegalArgumentException("not JSON: " + v.getClass());
    }

    /** Python's repr of a float: 3.0, 0.1, 1e-05 (written here as 1E-5, which JSON reads the same). */
    static String number(double d) {
        if (d == Math.rint(d) && Math.abs(d) < 1e16) return (long) d + ".0";
        return Double.toString(d);
    }

    static void string(StringBuilder out, String s) {
        out.append('"');
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            switch (c) {
                case '"': out.append("\\\""); break;
                case '\\': out.append("\\\\"); break;
                case '\n': out.append("\\n"); break;
                case '\r': out.append("\\r"); break;
                case '\t': out.append("\\t"); break;
                case '\b': out.append("\\b"); break;
                case '\f': out.append("\\f"); break;
                default:
                    if (c < 0x20 || c > 0x7e) out.append(String.format("\\u%04x", (int) c));
                    else out.append(c);
            }
        }
        out.append('"');
    }

    /** A number as formats/figure.json steps.words writes it (recorder.py number_words). */
    static String numberWords(Object v) {
        if (v instanceof Long) return v.toString();
        double d = (Double) v;
        if (Double.isInfinite(d)) return d > 0 ? "∞" : "-∞";
        if (d == Math.rint(d) && Math.abs(d) < 1e16) return Long.toString((long) d);
        String t = Double.toString(d);
        if (t.contains("E")) t = new BigDecimal(t).toPlainString();
        return t;
    }
}
