class Solution {
    public double[] calcEquation(List<List<String>> equations, double[] values, List<List<String>> queries) {
        Map<String, Map<String, Double>> graph = new HashMap<>();
        for (int i = 0; i < equations.size(); i++) {
            String a = equations.get(i).get(0);
            String b = equations.get(i).get(1);
            double value = values[i];
            double inverse = 1.0 / value;
            graph.computeIfAbsent(a, k -> new HashMap<>()).put(b, value);
            graph.computeIfAbsent(b, k -> new HashMap<>()).put(a, inverse);
        }
        double[] answers = new double[queries.size()];
        for (int q = 0; q < queries.size(); q++) {
            String start = queries.get(q).get(0);
            String goal = queries.get(q).get(1);
            double answer = -1.0;
            if (graph.containsKey(start)) {
                // The names still to visit, and beside each one the value carried to it.
                Deque<String> stack = new ArrayDeque<>();
                Deque<Double> carries = new ArrayDeque<>();
                Set<String> seen = new HashSet<>();
                stack.push(start);
                carries.push(1.0);
                seen.add(start);
                while (!stack.isEmpty()) {
                    String node = stack.pop();
                    double carried = carries.pop();
                    if (node.equals(goal)) {
                        answer = carried;
                        break;
                    }
                    for (Map.Entry<String, Double> link : graph.get(node).entrySet()) {
                        String nxt = link.getKey();
                        double step = link.getValue();
                        double product = carried * step;
                        if (!seen.contains(nxt)) {
                            seen.add(nxt);
                            stack.push(nxt);
                            carries.push(product);
                        }
                    }
                }
            }
            answers[q] = answer;
        }
        return answers;
    }
}
