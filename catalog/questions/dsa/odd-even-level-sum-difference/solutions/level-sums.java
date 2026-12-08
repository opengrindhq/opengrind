class Solution {
    public int oddEvenLevelSumDifference(int[] values) {
        int n = values.length;
        if (values[0] == -1) return 0;
        long oddSum = 0, evenSum = 0;
        List<Integer> level = new ArrayList<>();
        level.add(values[0]);
        int nextSlot = 1, depth = 1;
        while (!level.isEmpty()) {
            long levelSum = 0;
            for (int v : level) levelSum += v;
            if (depth % 2 == 1) oddSum += levelSum; else evenSum += levelSum;
            List<Integer> children = new ArrayList<>();
            for (int i = 0; i < level.size(); i++) {
                for (int k = 0; k < 2; k++) {
                    int v = nextSlot < n ? values[nextSlot] : -1;
                    nextSlot++;
                    if (v != -1) children.add(v);
                }
            }
            level = children;
            depth++;
        }
        return (int) Math.abs(oddSum - evenSum);
    }
}
