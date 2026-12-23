class Solution {
    public List<String> findItinerary(String[][] tickets) {
        String[][] sorted = tickets.clone();
        Arrays.sort(sorted, (a, b) -> {
            int byFrom = b[0].compareTo(a[0]);
            return byFrom != 0 ? byFrom : b[1].compareTo(a[1]);
        });
        Map<String, List<String>> graph = new HashMap<>();
        for (String[] ticket : sorted) {
            graph.computeIfAbsent(ticket[0], k -> new ArrayList<>()).add(ticket[1]);
        }
        Deque<String> stack = new ArrayDeque<>();
        stack.push("JFK");
        List<String> route = new ArrayList<>();
        while (!stack.isEmpty()) {
            String top = stack.peek();
            List<String> options = graph.get(top);
            if (options != null && !options.isEmpty()) {
                stack.push(options.remove(options.size() - 1));
            } else {
                // No ticket left: everything after this stop is already recorded.
                route.add(stack.pop());
            }
        }
        Collections.reverse(route);
        return route;
    }
}
