class Solution {
    public long maximumTotalSum(int[] maximumHeight) {
        Set<Integer> taken = new HashSet<>();
        long total = 0;
        for (int cap : maximumHeight) {
            int height = cap;
            while (taken.contains(height)) height--;
            if (height < 1) return -1;
            taken.add(height);
            total += height;
        }
        return total;
    }
}
