class Solution {
    public List<Integer> loyalCustomers(int[] firstCustomers, int[] firstPages, int[] secondCustomers, int[] secondPages) {
        Map<Integer, Set<Integer>> first = new HashMap<>();
        Map<Integer, Set<Integer>> second = new HashMap<>();
        for (int i = 0; i < firstCustomers.length; i++) {
            first.computeIfAbsent(firstCustomers[i], k -> new HashSet<>()).add(firstPages[i]);
        }
        for (int i = 0; i < secondCustomers.length; i++) {
            second.computeIfAbsent(secondCustomers[i], k -> new HashSet<>()).add(secondPages[i]);
        }
        List<Integer> result = new ArrayList<>();
        for (int customer : first.keySet()) {
            if (!second.containsKey(customer)) continue;
            // A page viewed on both days is in the joined set once.
            Set<Integer> together = new HashSet<>(first.get(customer));
            together.addAll(second.get(customer));
            if (together.size() >= 2) result.add(customer);
        }
        return result;
    }
}
