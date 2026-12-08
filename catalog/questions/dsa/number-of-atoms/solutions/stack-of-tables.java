class Solution {
    public String countOfAtoms(String formula) {
        Deque<Map<String, Long>> frames = new ArrayDeque<>();
        frames.push(new HashMap<>());
        int i = 0, n = formula.length();
        while (i < n) {
            char ch = formula.charAt(i);
            if (ch == '(') {
                frames.push(new HashMap<>());
                i++;
            } else if (ch == ')') {
                i++;
                int start = i;
                while (i < n && Character.isDigit(formula.charAt(i))) i++;
                long times = start == i ? 1 : Long.parseLong(formula.substring(start, i));
                Map<String, Long> group = frames.pop();
                Map<String, Long> below = frames.peek();
                for (Map.Entry<String, Long> entry : group.entrySet()) {
                    below.merge(entry.getKey(), entry.getValue() * times, Long::sum);
                }
            } else {
                int start = i++;
                while (i < n && Character.isLowerCase(formula.charAt(i))) i++;
                String name = formula.substring(start, i);
                int countStart = i;
                while (i < n && Character.isDigit(formula.charAt(i))) i++;
                long count = countStart == i ? 1 : Long.parseLong(formula.substring(countStart, i));
                frames.peek().merge(name, count, Long::sum);
            }
        }
        TreeMap<String, Long> totals = new TreeMap<>(frames.peek());
        StringBuilder out = new StringBuilder();
        for (Map.Entry<String, Long> entry : totals.entrySet()) {
            out.append(entry.getKey());
            if (entry.getValue() > 1) out.append(entry.getValue());
        }
        return out.toString();
    }
}
