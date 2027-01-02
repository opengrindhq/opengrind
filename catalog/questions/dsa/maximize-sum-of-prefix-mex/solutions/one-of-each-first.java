class Solution {
    public long maxPrefixMexSum(int[] arr) {
        int[] sorted = arr.clone();
        Arrays.sort(sorted);
        List<Integer> firsts = new ArrayList<>();
        List<Integer> spares = new ArrayList<>();
        for (int value : sorted) {
            if (!firsts.isEmpty() && firsts.get(firsts.size() - 1) == value) spares.add(value);
            else firsts.add(value);
        }
        List<Integer> order = new ArrayList<>(firsts);
        order.addAll(spares);

        long total = 0;
        int mex = 0;
        for (int placed = 1; placed <= order.size(); placed++) {
            int value = order.get(placed - 1);
            // Only the value the MEX is waiting for can raise it.
            if (value == mex) mex++;
            total += mex;
        }
        return total;
    }
}
