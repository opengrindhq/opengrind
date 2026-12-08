class Succession {
    private final String king;
    // Each parent's children, in birth order.
    private final Map<String, List<String>> children = new HashMap<>();
    private final Set<String> dead = new HashSet<>();

    public Succession(String kingName) {
        this.king = kingName;
    }

    public void birth(String parentName, String childName) {
        children.computeIfAbsent(parentName, k -> new ArrayList<>()).add(childName);
    }

    public void death(String name) {
        dead.add(name);
    }

    public List<String> getInheritanceOrder() {
        List<String> order = new ArrayList<>();
        Deque<String> stack = new ArrayDeque<>();
        stack.push(king);
        while (!stack.isEmpty()) {
            String name = stack.pop();
            if (!dead.contains(name)) order.add(name);
            List<String> kids = children.getOrDefault(name, Collections.emptyList());
            // Reversed, so the eldest child is on top of the stack and is walked first.
            for (int i = kids.size() - 1; i >= 0; i--) stack.push(kids.get(i));
        }
        return order;
    }
}
