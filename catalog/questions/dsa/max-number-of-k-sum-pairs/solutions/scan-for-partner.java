class Solution {
    public int maxOperations(int[] nums, int k) {
        List<Integer> remaining = new ArrayList<>();
        for (int x : nums) {
            remaining.add(x);
        }
        int operations = 0;
        boolean found = true;
        while (found) {
            found = false;
            for (int i = 0; i < remaining.size() && !found; i++) {
                int first = remaining.get(i);
                for (int j = i + 1; j < remaining.size(); j++) {
                    int second = remaining.get(j);
                    if (first + second == k) {
                        // Remove the later index first, so the earlier one keeps its place.
                        remaining.remove(j);
                        remaining.remove(i);
                        operations++;
                        found = true;
                        break;
                    }
                }
            }
        }
        return operations;
    }
}
