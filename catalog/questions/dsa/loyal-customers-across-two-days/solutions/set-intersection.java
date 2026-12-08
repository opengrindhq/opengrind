class Solution {
    public List<Integer> loyalCustomers(int[] firstCustomers, int[] firstPages, int[] secondCustomers, int[] secondPages) {
        Map<Integer, Set<Integer>> first = new HashMap<>();
        for (int i = 0; i < firstCustomers.length; i++) {
            first.computeIfAbsent(firstCustomers[i], k -> new HashSet<>()).add(firstPages[i]);
        }
        Map<Integer, Set<Integer>> second = new HashMap<>();
        for (int i = 0; i < secondCustomers.length; i++) {
            second.computeIfAbsent(secondCustomers[i], k -> new HashSet<>()).add(secondPages[i]);
        }
        List<Integer> result = new ArrayList<>();
        for (Map.Entry<Integer, Set<Integer>> e : first.entrySet()) {
            Set<Integer> other = second.get(e.getKey());
            if (other == null) continue;
            Set<Integer> all = new HashSet<>(e.getValue());
            all.addAll(other);
            if (all.size() >= 2) result.add(e.getKey());
        }
        return result;
    }
}
