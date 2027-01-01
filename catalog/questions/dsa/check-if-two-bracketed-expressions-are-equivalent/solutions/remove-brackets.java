class Solution {
    public boolean checkEquivalent(String s1, String s2) {
        return Arrays.equals(net(flatten(s1)), net(flatten(s2)));
    }

    private String flatten(String expr) {
        while (expr.indexOf('(') >= 0) {
            int start = expr.lastIndexOf('('); // the last bracket to open has no bracket inside it
            int end = expr.indexOf(')', start);
            String inside = withSign(expr.substring(start + 1, end));
            String before = expr.substring(0, start);
            String opened = before.endsWith("-") ? flip(inside) : inside;
            if (before.endsWith("+") || before.endsWith("-")) before = before.substring(0, before.length() - 1);
            String shorter = before + opened + expr.substring(end + 1);
            expr = shorter;
        }
        return withSign(expr);
    }

    private String withSign(String text) {
        return text.startsWith("+") || text.startsWith("-") ? text : "+" + text;
    }

    private String flip(String text) {
        StringBuilder out = new StringBuilder();
        for (char ch : text.toCharArray()) {
            if (ch == '+') out.append('-');
            else if (ch == '-') out.append('+');
            else out.append(ch);
        }
        return out.toString();
    }

    private int[] net(String flat) {
        int[] totals = new int[26];
        for (int i = 1; i < flat.length(); i += 2) { // a sign, a letter, a sign, a letter
            totals[flat.charAt(i) - 'a'] += flat.charAt(i - 1) == '-' ? -1 : 1;
        }
        return totals;
    }
}
