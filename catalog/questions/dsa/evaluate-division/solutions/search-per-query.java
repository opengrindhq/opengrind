class Solution {
    public double[] calcEquation(List<List<String>> equations, double[] values, List<List<String>> queries) {
        Map<String, Map<String, Double>> edges = new HashMap<>();
        for (int i = 0; i < equations.size(); i++) {
            String a = equations.get(i).get(0);
            String b = equations.get(i).get(1);
            edges.computeIfAbsent(a, k -> new HashMap<>()).put(b, values[i]);
            edges.computeIfAbsent(b, k -> new HashMap<>()).put(a, 1.0 / values[i]);
        }
        double[] answers = new double[queries.size()];
        for (int q = 0; q < queries.size(); q++) {
            String start = queries.get(q).get(0);
            String goal = queries.get(q).get(1);
            double answer = -1.0;
            if (edges.containsKey(start)) {
                Deque<String> nodes = new ArrayDeque<>();
                Deque<Double> carries = new ArrayDeque<>();
                Set<String> seen = new HashSet<>();
                nodes.push(start);
                carries.push(1.0);
                seen.add(start);
                while (!nodes.isEmpty()) {
                    String node = nodes.pop();
                    double carried = carries.pop();
                    if (node.equals(goal)) {
                        answer = carried;
                        break;
                    }
                    for (Map.Entry<String, Double> e : edges.get(node).entrySet()) {
                        if (seen.add(e.getKey())) {
                            nodes.push(e.getKey());
                            carries.push(carried * e.getValue());
                        }
                    }
                }
            }
            answers[q] = answer;
        }
        return answers;
    }
}
