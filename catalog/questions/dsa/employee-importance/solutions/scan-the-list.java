class Solution {
    public int getImportance(List<Employee> employees, int id) {
        int total = 0;
        // Ids of the employees still to add.
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(id);
        while (!stack.isEmpty()) {
            int taken = stack.pop();
            // Read the list from the top until this id turns up.
            int read = 1;
            while (employees.get(read - 1).id != taken) read++;
            Employee current = employees.get(read - 1);
            total += current.importance;
            for (int s : current.subordinates) stack.push(s);
        }
        return total;
    }
}
