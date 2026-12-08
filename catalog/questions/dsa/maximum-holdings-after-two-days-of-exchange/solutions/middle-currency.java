class Solution {
    public double maxAmount(String initialCurrency, List<List<String>> pairs1, double[] rates1,
                            List<List<String>> pairs2, double[] rates2) {
        Map<String, Double> day1 = amountsFromStart(initialCurrency, pairs1, rates1);
        Map<String, Double> day2 = amountsFromStart(initialCurrency, pairs2, rates2);
        double best = 1.0;
        for (Map.Entry<String, Double> item : day1.entrySet()) {
            if (day2.containsKey(item.getKey())) {
                best = Math.max(best, item.getValue() / day2.get(item.getKey()));
            }
        }
        return best;
    }

    private Map<String, Double> amountsFromStart(String start, List<List<String>> pairs, double[] rates) {
        Map<String, List<Object[]>> graph = new HashMap<>();
        for (int i = 0; i < pairs.size(); i++) {
            String a = pairs.get(i).get(0), b = pairs.get(i).get(1);
            graph.computeIfAbsent(a, k -> new ArrayList<>()).add(new Object[]{b, rates[i]});
            graph.computeIfAbsent(b, k -> new ArrayList<>()).add(new Object[]{a, 1.0 / rates[i]});
        }
        Map<String, Double> value = new HashMap<>();
        value.put(start, 1.0);
        Deque<String> stack = new ArrayDeque<>();
        stack.push(start);
        while (!stack.isEmpty()) {
            String cur = stack.pop();
            for (Object[] edge : graph.getOrDefault(cur, new ArrayList<>())) {
                String next = (String) edge[0];
                if (!value.containsKey(next)) {
                    value.put(next, value.get(cur) * (Double) edge[1]);
                    stack.push(next);
                }
            }
        }
        return value;
    }
}
