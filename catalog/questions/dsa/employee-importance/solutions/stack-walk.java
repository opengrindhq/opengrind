class Solution {
    public int getImportance(List<Employee> employees, int id) {
        Map<Integer, Employee> byId = new HashMap<>();
        for (Employee e : employees) byId.put(e.id, e);
        int total = 0;
        // An explicit stack of ids still to add; no recursion, so long chains of reports are fine.
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(id);
        while (!stack.isEmpty()) {
            int taken = stack.pop();
            Employee current = byId.get(taken);
            total += current.importance;
            for (int s : current.subordinates) stack.push(s);
        }
        return total;
    }
}
