class Solution {
    public int importance(List<Employee> employees, int id) {
        Map<Integer, Employee> byId = new HashMap<>();
        for (Employee e : employees) byId.put(e.id, e);
        return total(byId, id);
    }

    private int total(Map<Integer, Employee> byId, int i) {
        int sum = byId.get(i).importance;
        for (int s : byId.get(i).subordinates) sum += total(byId, s);
        return sum;
    }
}
