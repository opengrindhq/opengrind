class Solution {
    public int arrayPairSum(int[] nums) {
        List<Integer> remaining = new ArrayList<>();
        for (int num : nums) {
            remaining.add(num);
        }
        int total = 0;
        while (!remaining.isEmpty()) {
            int first = 0;
            for (int i = 1; i < remaining.size(); i++) {
                if (remaining.get(i) < remaining.get(first)) first = i;
            }
            int smallest = remaining.remove(first);
            int second = 0;
            for (int i = 1; i < remaining.size(); i++) {
                if (remaining.get(i) < remaining.get(second)) second = i;
            }
            int partner = remaining.remove(second); // lost: only smallest counts
            total += smallest;
        }
        return total;
    }
}
